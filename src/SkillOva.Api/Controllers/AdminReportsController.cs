using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AdminReportsController(ApplicationDbContext db) => _db = db;

        // ✅ عرض السجلات (Audit Logs) مع Pagination
        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs(int pageNumber = 1, int pageSize = 20)
        {
            var query = _db.AuditLogs.AsNoTracking().OrderByDescending(l => l.CreatedAt);

            var total = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new { total, pageNumber, pageSize, items });
        }

        // ✅ إحصائيات الـ Dashboard
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var today = DateTime.UtcNow.Date;

            var activeUsers = await _db.Users.CountAsync();
            var todayRevenue = await _db.CashReceipts.Where(r => r.PaymentDate >= today).SumAsync(r => r.Amount);
            var weekRevenue = await _db.CashReceipts.Where(r => r.PaymentDate >= today.AddDays(-7)).SumAsync(r => r.Amount);

            return Ok(new
            {
                ActiveUsers = activeUsers,
                TodayRevenue = todayRevenue,
                WeekRevenue = weekRevenue
            });
        }

        // ✅ الكورسات الأكثر شعبية
        [HttpGet("popular-courses")]
        public async Task<IActionResult> GetPopularCourses()
        {
            var popular = await _db.Enrollments
                .Include(e => e.Course)
                .GroupBy(e => e.Course.Title)
                .Select(g => new { Course = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();

            return Ok(popular);
        }

        // ✅ نسبة استخدام الخصومات
        [HttpGet("discount-usage")]
        public async Task<IActionResult> GetDiscountUsage()
        {
            var totalSubs = await _db.Enrollments.CountAsync();
            var discounted = await _db.Enrollments.Where(e => e.CouponId != null).CountAsync();

            double percent = totalSubs == 0 ? 0 : (discounted * 100.0 / totalSubs);

            return Ok(new { Total = totalSubs, Discounted = discounted, Percent = percent });
        }

        // ✅ تقرير الاشتراكات (Enrollments)
        [HttpGet("enrollments")]
        public async Task<IActionResult> GetEnrollmentsReport(DateTime? from = null, DateTime? to = null)
        {
            var query = _db.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .AsQueryable();

            if (from.HasValue) query = query.Where(e => e.PurchaseDate >= from.Value);
            if (to.HasValue) query = query.Where(e => e.PurchaseDate <= to.Value);

            var data = await query.Select(e => new
            {
                e.Id,
                Student = e.User.FullName,
                e.Course.Title,
                e.PurchaseDate,
                e.ExpiryDate,
                CouponUsed = e.Coupon != null ? e.Coupon.Code : null
            }).ToListAsync();

            return Ok(data);
        }

        // ✅ تقرير الكوبونات
        [HttpGet("coupons")]
        public async Task<IActionResult> GetCouponsReport()
        {
            var data = await _db.Coupons
                .Include(c => c.Course)
                .Select(c => new
                {
                    c.Code,
                    c.DiscountPercent,
                    c.ExpiryDate,
                    c.IsActive,
                    Course = c.Course.Title
                })
                .ToListAsync();

            return Ok(data);
        }

        // ✅ التقرير المالي
        [HttpGet("finance")]
        public async Task<IActionResult> GetFinancialReport(DateTime? from = null, DateTime? to = null)
        {
            var query = _db.CashReceipts
                .Include(r => r.User)
                .Include(r => r.Course)
                .AsQueryable();

            if (from.HasValue) query = query.Where(r => r.PaymentDate >= from.Value);
            if (to.HasValue) query = query.Where(r => r.PaymentDate <= to.Value);

            var data = await query.Select(r => new
            {
                r.Id,
                Student = r.User.FullName,
                r.Course.Title,
                r.Amount,
                r.PaymentMethod,
                r.PaymentDate
            }).ToListAsync();

            return Ok(data);
        }
    }
}
