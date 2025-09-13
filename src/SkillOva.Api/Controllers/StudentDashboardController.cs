using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using System.Security.Claims;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/student/dashboard")]
    [Authorize(Roles = "Student")]
    public class StudentDashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public StudentDashboardController(ApplicationDbContext db) => _db = db;

        // ✅ التقدم وآخر فيديو
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var enrollments = await _db.Enrollments
                .Include(e => e.Course)
                .Where(e => e.ApplicationUserId == userId)
                .ToListAsync();

            var lastVideo = await _db.Videos
                .OrderByDescending(v => v.Id)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                CoursesCount = enrollments.Count,
                EnrolledCourses = enrollments.Select(e => new { e.CourseId, e.Course.Title }),
                LastVideoWatched = lastVideo?.Title ?? "No video watched yet"
            });
        }
    }
}
