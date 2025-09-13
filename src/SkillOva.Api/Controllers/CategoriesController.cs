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
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;

        public CategoriesController(ApplicationDbContext db, AuditLogService audit)
        {
            _db = db;
            _audit = audit;
        }

        // ✅ جميع الأقسام الرئيسية مع الأبناء (هرمية)
        [HttpGet("hierarchy")]
        public async Task<IActionResult> GetHierarchy()
        {
            var categories = await _db.Categories
                .Include(c => c.Children)
                .ThenInclude(c => c.Children)
                .Where(c => c.ParentId == null)
                .ToListAsync();

            return Ok(new { message = "تم جلب الهيكلية", categories });
        }

        // ✅ الأقسام الفرعية لقسم معين
        [HttpGet("children/{parentId}")]
        public async Task<IActionResult> GetChildren(int parentId)
        {
            var children = await _db.Categories.Where(c => c.ParentId == parentId).ToListAsync();
            return Ok(new { message = "تم جلب الأقسام الفرعية", children });
        }

        // ✅ جميع الأقسام مع Pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetAllPaged(int pageNumber = 1, int pageSize = 20)
        {
            var query = _db.Categories.AsNoTracking().OrderBy(c => c.Id);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new { total, pageNumber, pageSize, items });
        }

        // ✅ إنشاء قسم جديد
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create(string name, string? description, string? iconUrl, int? parentId)
        {
            if (string.IsNullOrWhiteSpace(name)) return BadRequest("الاسم مطلوب");

            var category = new Category { Name = name, Description = description, IconUrl = iconUrl, ParentId = parentId };

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            await _audit.LogAsync("Create", "Category", category.Id.ToString());

            return Ok(new { message = "تم إنشاء القسم", category });
        }

        // ✅ تعديل قسم
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, string name, string? description, string? iconUrl, int? parentId)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category == null) return NotFound("القسم غير موجود");

            category.Name = name;
            category.Description = description;
            category.IconUrl = iconUrl;
            category.ParentId = parentId;

            await _db.SaveChangesAsync();
            await _audit.LogAsync("Update", "Category", id.ToString());

            return Ok(new { message = "تم تحديث القسم", category });
        }

        // ✅ حذف قسم مع حماية
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _db.Categories
                .Include(c => c.Children)
                .Include(c => c.Courses)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return NotFound("❌ القسم غير موجود");

            // 🛑 حماية: لا يمكن حذف إذا فيه SubCategories أو كورسات
            if (category.Children.Any() || category.Courses.Any())
            {
                return BadRequest("❌ لا يمكن حذف القسم لأنه يحتوي على أقسام فرعية أو كورسات. احذفهم أولاً.");
            }

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            await _audit.LogAsync("Delete", "Category", id.ToString());

            return Ok(new { message = "✅ تم حذف القسم" });
        }
    }
}
