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
    public class FileResourcesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly GoogleDriveService _drive;

        public FileResourcesController(ApplicationDbContext db, GoogleDriveService drive)
        {
            _db = db;
            _drive = drive;
        }

        // ✅ رفع ملف وربطه بكورس
        [HttpPost("upload/{courseId}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> UploadFile(int courseId, IFormFile file)
        {
            var course = await _db.Courses.FindAsync(courseId);
            if (course == null) return NotFound("Course not found");

            if (string.IsNullOrEmpty(course.DriveFilesFolderId))
                return BadRequest("لم يتم تهيئة فولدر الملفات لهذا الكورس");

            using var stream = file.OpenReadStream();
            var result = await _drive.UploadFileAsync(
                stream,
                file.FileName,
                file.ContentType,
                course.DriveFilesFolderId // ✅ نمرر Parent Folder
            );

            var resource = new FileResource
            {
                FileName = file.FileName,
                CourseId = courseId,
                FileId = result.Id,
                ViewLink = result.ViewLink
            };

            _db.FileResources.Add(resource);
            await _db.SaveChangesAsync();

            return Ok(new { message = "تم رفع الملف بنجاح", resource });
        }

        // ✅ استرجاع ملفات الكورس
        [HttpGet("course/{courseId}")]
        [Authorize(Roles = "Student,Admin,SuperAdmin")]
        public async Task<IActionResult> GetCourseFiles(int courseId)
        {
            var files = await _db.FileResources
                .Where(f => f.CourseId == courseId)
                .Select(f => new { f.Id, f.FileName, f.ViewLink })
                .ToListAsync();

            return Ok(files);
        }
    }
}
