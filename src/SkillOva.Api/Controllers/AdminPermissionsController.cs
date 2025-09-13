using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Core.Entities;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")] // فقط الإدمن الرئيسي
    public class AdminPermissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AdminPermissionsController(ApplicationDbContext db) => _db = db;

        // ✅ عرض صلاحيات إدمن فرعي
        [HttpGet("{adminId}")]
        public async Task<IActionResult> GetPermissions(string adminId)
        {
            var perms = await _db.AdminPermissions.FirstOrDefaultAsync(p => p.AdminId == adminId);
            if (perms == null) return NotFound(new { message = "No permissions found for this admin" });
            return Ok(perms);
        }

        // ✅ تعديل أو إنشاء صلاحيات إدمن فرعي
        [HttpPut("{adminId}")]
        public async Task<IActionResult> UpdatePermissions(string adminId, [FromBody] AdminPermission dto)
        {
            var perms = await _db.AdminPermissions.FirstOrDefaultAsync(p => p.AdminId == adminId);

            if (perms == null)
            {
                dto.AdminId = adminId;
                _db.AdminPermissions.Add(dto);
            }
            else
            {
                perms.CanManageCourses = dto.CanManageCourses;
                perms.CanManageCategories = dto.CanManageCategories;
                perms.CanManageCoupons = dto.CanManageCoupons;
                perms.CanManageUsers = dto.CanManageUsers;
                perms.CanViewReports = dto.CanViewReports;
                perms.CanEditSettings = dto.CanEditSettings;
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = "Permissions updated successfully" });
        }
    }
}
