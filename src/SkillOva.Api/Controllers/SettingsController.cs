using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;
using SkillOva.Core.Entities;
using SkillOva.Api.Services;

namespace SkillOva.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly AuditLogService _audit;

        public SettingsController(ApplicationDbContext db, AuditLogService audit)
        {
            _db = db;
            _audit = audit;
        }

        // ✅ جلب الإعدادات
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var settings = await _db.SiteSettings.FirstOrDefaultAsync();
            return Ok(new { message = "تم جلب الإعدادات", settings });
        }

        // ✅ تحديث الإعدادات
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] SiteSetting setting)
        {
            var current = await _db.SiteSettings.FirstOrDefaultAsync();

            if (current == null)
            {
                _db.SiteSettings.Add(setting);
            }
            else
            {
                current.LogoUrl = setting.LogoUrl;
                current.ThemeColor = setting.ThemeColor;
                current.RegistrationPolicy = setting.RegistrationPolicy;
                current.ContactPhone = setting.ContactPhone;
                current.ContactEmail = setting.ContactEmail;
                current.Vision = setting.Vision;
                current.Mission = setting.Mission;
            }

            await _db.SaveChangesAsync();
            await _audit.LogAsync("Update", "Settings", "1");

            return Ok(new { message = "تم تحديث الإعدادات", setting });
        }
    }
}
