using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Api.DTOs;
using SkillOva.Api.Services;
using SkillOva.Core.Entities;
using System.Security.Claims;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class CouponsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;

        public CouponsController(ApplicationDbContext db, AuditLogService audit)
        {
            _db = db;
            _audit = audit;
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 20)
        {
            var query = _db.Coupons.AsNoTracking().OrderByDescending(c => c.Id);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new { message = "تم جلب الكوبونات", total, pageNumber, pageSize, items });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CouponDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Code) || dto.Code.Length != 7)
                    return BadRequest(new { message = "كود التفعيل يجب أن يكون 7 أحرف" });

                if (await _db.Coupons.AnyAsync(c => c.Code == dto.Code))
                    return BadRequest(new { message = "الكود مستخدم مسبقاً" });

                var createdBy = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

                var entity = new Coupon
                {
                    Code = dto.Code.ToUpperInvariant(),
                    DiscountPercent = Math.Clamp(dto.DiscountPercent, 0, 100),
                    ExpiryDate = dto.ExpiryDate,
                    IsActive = dto.IsActive,
                    CreatedByUserId = createdBy
                };

                _db.Coupons.Add(entity);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Create", "Coupon", entity.Id.ToString());

                return Ok(new { message = "تم إنشاء الكوبون", entity });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Coupon", $"Create: {ex.Message}");
                return StatusCode(500, "خطأ أثناء إنشاء الكوبون");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CouponDto dto)
        {
            try
            {
                var entity = await _db.Coupons.FindAsync(id);
                if (entity is null) return NotFound(new { message = "الكوبون غير موجود" });

                if (!string.Equals(entity.Code, dto.Code, StringComparison.OrdinalIgnoreCase))
                {
                    if (await _db.Coupons.AnyAsync(c => c.Code == dto.Code))
                        return BadRequest(new { message = "الكود مستخدم مسبقاً" });
                    entity.Code = dto.Code.ToUpperInvariant();
                }

                entity.DiscountPercent = Math.Clamp(dto.DiscountPercent, 0, 100);
                entity.ExpiryDate = dto.ExpiryDate;
                entity.IsActive = dto.IsActive;

                await _db.SaveChangesAsync();
                await _audit.LogAsync("Update", "Coupon", id.ToString());

                return Ok(new { message = "تم تحديث الكوبون", entity });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Coupon", $"Update: {ex.Message}");
                return StatusCode(500, "خطأ أثناء تحديث الكوبون");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = await _db.Coupons.FindAsync(id);
                if (entity is null) return NotFound(new { message = "الكوبون غير موجود" });

                _db.Coupons.Remove(entity);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Delete", "Coupon", id.ToString());

                return Ok(new { message = "تم حذف الكوبون" });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Coupon", $"Delete: {ex.Message}");
                return StatusCode(500, "خطأ أثناء حذف الكوبون");
            }
        }
    }
}
