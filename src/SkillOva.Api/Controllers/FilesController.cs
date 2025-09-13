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
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class FilesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;
        private readonly GoogleDriveService _drive;

        public FilesController(ApplicationDbContext db, AuditLogService audit, GoogleDriveService drive)
        {
            _db = db;
            _audit = audit;
            _drive = drive;
        }

        // ✅ جميع الملفات الخاصة بكورس
        [HttpGet("{courseId}")]
        public async Task<IActionResult> GetCourseFiles(int courseId)
        {
            try
            {
                var files = await _db.FileResources
                    .Where(f => f.CourseId == courseId)
                    .OrderBy(f => f.Id)
                    .ToListAsync();

                return Ok(new { message = "تم جلب الملفات بنجاح", files });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "File", $"GetCourseFiles: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء جلب الملفات");
            }
        }

        // ✅ ملف واحد
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetFile(int id)
        {
            try
            {
                var file = await _db.FileResources
                    .Include(f => f.Course)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (file == null) return NotFound(new { message = "الملف غير موجود" });

                return Ok(new { message = "تم جلب الملف بنجاح", file });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "File", $"GetFile: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء جلب الملف");
            }
        }

        // ✅ رفع ملف
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(int courseId, IFormFile file)
        {
            try
            {
                var course = await _db.Courses.FindAsync(courseId);
                if (course == null) return BadRequest("الكورس غير موجود");

                if (string.IsNullOrEmpty(course.DriveFilesFolderId))
                    return BadRequest("لم يتم تهيئة فولدر الملفات لهذا الكورس");

                using var stream = file.OpenReadStream();
                var (fileId, viewLink) = await _drive.UploadFileAsync(
      stream,
      file.FileName,
      file.ContentType,
      course.DriveFilesFolderId // 👈 فولدر الملفات الخاص بالكورس
  );


                var resource = new FileResource
                {
                    FileName = Path.GetFileName(file.FileName),
                    FileId = fileId,
                    ViewLink = viewLink,
                    CourseId = courseId
                };

                _db.FileResources.Add(resource);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Upload", "File", resource.Id.ToString());

                return Ok(new { message = "تم رفع الملف بنجاح", resource });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "File", $"UploadFile: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء رفع الملف");
            }
        }

        // ✅ تعديل ملف
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, string fileName)
        {
            try
            {
                var resource = await _db.FileResources.FindAsync(id);
                if (resource == null) return NotFound(new { message = "الملف غير موجود" });

                resource.FileName = fileName;

                await _db.SaveChangesAsync();
                await _audit.LogAsync("Update", "File", id.ToString());

                return Ok(new { message = "تم تحديث الملف بنجاح", resource });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "File", $"Update: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء تحديث الملف");
            }
        }

        // ✅ حذف ملف
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resource = await _db.FileResources.FindAsync(id);
                if (resource == null) return NotFound(new { message = "الملف غير موجود" });

                _db.FileResources.Remove(resource);
                await _db.SaveChangesAsync();
                await _audit.LogAsync("Delete", "File", id.ToString());

                return Ok(new { message = "تم حذف الملف بنجاح" });
            }
            catch (Exception ex)
            {
                await _audit.LogAsync("Error", "File", $"Delete: {ex.Message}");
                return StatusCode(500, "حدث خطأ أثناء حذف الملف");
            }
        }
    }
}
