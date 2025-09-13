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
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;
        private readonly GoogleDriveService _drive;

        public CoursesController(ApplicationDbContext db, AuditLogService audit, GoogleDriveService drive)
        {
            _db = db;
            _audit = audit;
            _drive = drive;
        }

        // ✅ جميع الكورسات مع التفاصيل
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _db.Courses
                .Include(c => c.Category)
                .Include(c => c.Videos)
                .Include(c => c.Files)
                .ToListAsync();

            return Ok(new { message = "تم جلب الكورسات", courses });
        }

        // ✅ الكورسات مع Pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedCourses(int pageNumber = 1, int pageSize = 10)
        {
            var query = _db.Courses.AsNoTracking().Include(c => c.Category);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new { total, pageNumber, pageSize, items });
        }

        // ✅ إنشاء كورس مع فولدر Google Drive
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create(string title, string description, decimal price, string instructorName, int categoryId)
        {
            var category = await _db.Categories
    .Include(c => c.Parent)
    .FirstOrDefaultAsync(c => c.Id == categoryId);


            if (category == null) return BadRequest("القسم غير موجود");

            var path = new List<string>();
            var current = category;
            while (current != null)
            {
                path.Insert(0, current.Name);
                current = current.Parent;
            }

            var (courseFolder, videosFolder, filesFolder) = await _drive.CreateCourseFolderStructureAsync(path, title);

            var course = new Course
            {
                Title = title,
                Description = description,
                Price = price,
                InstructorName = instructorName,
                CategoryId = categoryId,
                DriveCourseFolderId = courseFolder,
                DriveVideosFolderId = videosFolder,
                DriveFilesFolderId = filesFolder
            };

            _db.Courses.Add(course);
            await _db.SaveChangesAsync();
            await _audit.LogAsync("Create", "Course", course.Id.ToString());

            return Ok(new { message = "تم إنشاء الكورس", course });
        }

        // ✅ تعديل كورس
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, string title, string description, decimal price, string instructorName, int categoryId)
        {
            var course = await _db.Courses.FindAsync(id);
            if (course == null) return NotFound("الكورس غير موجود");

            var category = await _db.Categories.FindAsync(categoryId);
            if (category == null) return BadRequest("القسم غير موجود");

            course.Title = title;
            course.Description = description;
            course.Price = price;
            course.InstructorName = instructorName;
            course.CategoryId = categoryId;

            await _db.SaveChangesAsync();
            await _audit.LogAsync("Update", "Course", id.ToString());

            return Ok(new { message = "تم تحديث الكورس", course });
        }

        // ✅ حذف كورس مع حماية
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _db.Courses
                .Include(c => c.Videos)
                .Include(c => c.Files)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound("❌ الكورس غير موجود");

            // حماية: إذا فيه فيديوهات أو ملفات → ما ينحذف
            if (course.Videos.Any() || course.Files.Any())
            {
                return BadRequest("❌ لا يمكن حذف الكورس لأنه يحتوي على فيديوهات أو ملفات. احذفهم أولاً.");
            }

            // حذف فولدر Google Drive
            if (!string.IsNullOrEmpty(course.DriveCourseFolderId))
            {
                await _drive.DeleteFileOrFolderAsync(course.DriveCourseFolderId);
            }

            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();
            await _audit.LogAsync("Delete", "Course", id.ToString());

            return Ok(new { message = "✅ تم حذف الكورس" });
        }
    }
}
