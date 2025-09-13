using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Api.DTOs;
using SkillOva.Api.Services;
using SkillOva.Core.Entities;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class VideosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;
        private readonly GoogleDriveService _drive;

        public VideosController(ApplicationDbContext db, AuditLogService audit, GoogleDriveService drive)
        {
            _db = db;
            _audit = audit;
            _drive = drive;
        }

        // ✅ جميع فيديوهات الكورس
        [HttpGet("{courseId}")]
        public async Task<IActionResult> GetCourseVideos(int courseId)
        {
            try
            {
                var videos = await _db.Videos
                    .Where(v => v.CourseId == courseId)
                    .OrderBy(v => v.Id)
                    .ToListAsync();

                return Ok(new { message = "تم جلب الفيديوهات بنجاح", videos });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Video", $"GetCourseVideos: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء جلب الفيديوهات");
            }
        }

        // ✅ فيديو واحد
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetVideo(int id)
        {
            try
            {
                var video = await _db.Videos
                    .Include(v => v.Course)
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (video == null) return NotFound(new { message = "الفيديو غير موجود" });

                return Ok(new { message = "تم جلب الفيديو بنجاح", video });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Video", $"GetVideo: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء جلب الفيديو");
            }
        }

        // ✅ إضافة فيديو (عن طريق DTO)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VideoDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var course = await _db.Courses.FindAsync(dto.CourseId);
                if (course == null) return BadRequest("الكورس غير موجود");

                var existing = await _db.Videos
                    .FirstOrDefaultAsync(v => v.CourseId == dto.CourseId && v.Title == dto.Title);
                if (existing != null) return BadRequest("يوجد فيديو بنفس العنوان في هذا الكورس");

                var video = new Video
                {
                    Title = dto.Title,
                    FileId = dto.FileId,
                    ViewLink = dto.ViewLink,
                    IsFree = dto.IsFree,
                    CourseId = dto.CourseId
                };

                _db.Videos.Add(video);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Create", "Video", video.Id.ToString());

                return Ok(new { message = "تم إنشاء الفيديو بنجاح", video });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Video", $"Create: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء إنشاء الفيديو");
            }
        }

        // ✅ رفع فيديو فعلياً إلى Google Drive
        [HttpPost("upload")]
        public async Task<IActionResult> UploadVideo(int courseId, IFormFile file, bool isFree = false)
        {
            try
            {
                var course = await _db.Courses.FindAsync(courseId);
                if (course == null) return BadRequest("الكورس غير موجود");

                if (string.IsNullOrEmpty(course.DriveVideosFolderId))
                    return BadRequest("لم يتم تهيئة فولدر الفيديوهات لهذا الكورس");

                using var stream = file.OpenReadStream();
                var (fileId, viewLink) = await _drive.UploadFileAsync(
          stream,
          file.FileName,
          file.ContentType,
          course.DriveVideosFolderId // 👈 فولدر الفيديوهات الخاص بالكورس
      );


                var video = new Video
                {
                    Title = Path.GetFileNameWithoutExtension(file.FileName),
                    FileId = fileId,
                    ViewLink = viewLink,
                    IsFree = isFree,
                    CourseId = courseId
                };

                _db.Videos.Add(video);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Upload", "Video", video.Id.ToString());

                return Ok(new { message = "تم رفع الفيديو بنجاح", video });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Video", $"UploadVideo: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء رفع الفيديو");
            }
        }

        // ✅ تعديل فيديو
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] VideoDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var video = await _db.Videos.FindAsync(id);
                if (video == null) return NotFound(new { message = "الفيديو غير موجود" });

                var course = await _db.Courses.FindAsync(dto.CourseId);
                if (course == null) return BadRequest("الكورس غير موجود");

                var duplicate = await _db.Videos
                    .FirstOrDefaultAsync(v => v.CourseId == dto.CourseId && v.Title == dto.Title && v.Id != id);
                if (duplicate != null) return BadRequest("يوجد فيديو بنفس العنوان في هذا الكورس");

                video.Title = dto.Title;
                video.FileId = dto.FileId;
                video.ViewLink = dto.ViewLink;
                video.IsFree = dto.IsFree;
                video.CourseId = dto.CourseId;

                await _db.SaveChangesAsync();
                await _audit.LogAsync("Update", "Video", id.ToString());

                return Ok(new { message = "تم تحديث الفيديو بنجاح", video });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Video", $"Update: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء تحديث الفيديو");
            }
        }

        // ✅ حذف فيديو
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var video = await _db.Videos.FindAsync(id);
                if (video == null) return NotFound(new { message = "الفيديو غير موجود" });

                _db.Videos.Remove(video);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Delete", "Video", id.ToString());

                return Ok(new { message = "تم حذف الفيديو بنجاح" });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "Video", $"Delete: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء حذف الفيديو");
            }
        }
    }
}
