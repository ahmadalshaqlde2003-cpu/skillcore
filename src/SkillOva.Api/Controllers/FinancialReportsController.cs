using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/admin/reports")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class FinancialReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public FinancialReportsController(ApplicationDbContext db) => _db = db;

        // ✅ كشف مالي بين تاريخين
        [HttpGet("financial")]
        public async Task<IActionResult> GetFinancialReport(DateTime from, DateTime to)
        {
            var receipts = await _db.CashReceipts
                .Include(r => r.User)
                .Include(r => r.Course)
                .Where(r => r.PaymentDate >= from && r.PaymentDate <= to)
                .ToListAsync();

            var total = receipts.Sum(r => r.Amount);

            return Ok(new
            {
                TotalAmount = total,
                Count = receipts.Count,
                Details = receipts.Select(r => new
                {
                    r.User.Email,
                    r.Course.Title,
                    r.Amount,
                    r.PaymentDate,
                    r.PaymentMethod
                })
            });
        }
    }
}
