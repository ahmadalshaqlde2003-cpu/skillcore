using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Api.Services;
using SkillOva.Core.Entities;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriveController : ControllerBase
    {
        private readonly GoogleDriveService _drive;
        private readonly ApplicationDbContext _db;

        public DriveController(GoogleDriveService drive, ApplicationDbContext db)
        {
            _drive = drive;
            _db = db;
        }

        // ✅ رفع فيديو وربطه بكورس
        [HttpPost("upload-video/{courseId}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> UploadVideo(int courseId, IFormFile file, string title)
        {
            var course = await _db.Courses.FindAsync(courseId);
            if (course == null) return NotFound("Course not found");

            if (file == null || file.Length == 0)
                return BadRequest("File is empty");

            if (string.IsNullOrEmpty(course.DriveVideosFolderId))
                return BadRequest("لم يتم تهيئة فولدر الفيديوهات لهذا الكورس");

            using var stream = file.OpenReadStream();
            var result = await _drive.UploadFileAsync(
                stream,
                file.FileName,
                file.ContentType,
                course.DriveVideosFolderId // 👈 إضافة مهمة
            );

            var video = new Video
            {
                Title = title,
                CourseId = courseId,
                FileId = result.Id,
                ViewLink = result.ViewLink
            };

            _db.Videos.Add(video);
            await _db.SaveChangesAsync();

            return Ok(video);
        }

        // ✅ إرجاع كل فيديوهات الكورس للطالب
        [HttpGet("course-videos/{courseId}")]
        [Authorize(Roles = "Student,Admin,SuperAdmin")]
        public async Task<IActionResult> GetCourseVideos(int courseId)
        {
            var videos = await _db.Videos
                .Where(v => v.CourseId == courseId)
                .Select(v => new
                {
                    v.Id,
                    v.Title,
                    v.ViewLink
                })
                .ToListAsync();

            return Ok(videos);
        }
    }
}
