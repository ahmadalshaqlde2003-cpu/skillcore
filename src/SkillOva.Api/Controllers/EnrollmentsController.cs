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
    [Authorize(Roles = "Student,Admin,SuperAdmin")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;

        public EnrollmentsController(ApplicationDbContext db, AuditLogService audit)
        {
            _db = db;
            _audit = audit;
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> MyCourses()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
                var data = await _db.Enrollments
                    .AsNoTracking()
                    .Include(e => e.Course)
                    .Where(e => e.ApplicationUserId == userId)
                    .OrderByDescending(e => e.PurchaseDate)
                    .Select(e => new
                    {
                        e.CourseId,
                        e.Course.Title,
                        e.Course.IconUrl,
                        e.ExpiryDate,
                        e.PurchaseDate
                    })
                    .ToListAsync();

                return Ok(new { message = "تم جلب كورسات الطالب", data });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Enrollment", $"MyCourses: {ex.Message}");
                return StatusCode(500, "خطأ أثناء جلب الكورسات");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> EnrollStudent([FromBody] EnrollmentDto dto)
        {
            try
            {
                var user = await _db.Users.FindAsync(dto.UserId);
                var course = await _db.Courses.FindAsync(dto.CourseId);
                if (user == null || course == null)
                    return BadRequest("المستخدم أو الكورس غير موجود");

                var exists = await _db.Enrollments
                    .AnyAsync(e => e.ApplicationUserId == dto.UserId && e.CourseId == dto.CourseId);
                if (exists) return BadRequest("الطالب مسجل مسبقاً في هذا الكورس");

                var enrollment = new Enrollment
                {
                    ApplicationUserId = dto.UserId,
                    CourseId = dto.CourseId,
                    PurchaseDate = DateTime.UtcNow,
                    ExpiryDate = dto.ExpiryDate
                };

                _db.Enrollments.Add(enrollment);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Create", "Enrollment", enrollment.Id.ToString());

                return Ok(new { message = "تم تسجيل الطالب بنجاح", enrollment });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Enrollment", $"Create: {ex.Message}");
                return StatusCode(500, "خطأ أثناء تسجيل الطالب");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var enrollment = await _db.Enrollments.FindAsync(id);
                if (enrollment == null) return NotFound("التسجيل غير موجود");

                _db.Enrollments.Remove(enrollment);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Delete", "Enrollment", id.ToString());

                return Ok(new { message = "تم حذف التسجيل بنجاح" });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Enrollment", $"Delete: {ex.Message}");
                return StatusCode(500, "خطأ أثناء حذف التسجيل");
            }
        }
    }
}
