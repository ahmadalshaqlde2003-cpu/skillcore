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
    [Authorize(Roles = "SuperAdmin")]
    public class EmailSettingsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly EmailService _emailService;

        public EmailSettingsController(ApplicationDbContext db, EmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        // ✅ جلب الإعدادات
        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            var settings = await _db.EmailSettings.FirstOrDefaultAsync();
            return Ok(settings);
        }

        // ✅ تحديث الإعدادات
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EmailSetting dto)
        {
            var current = await _db.EmailSettings.FirstOrDefaultAsync();
            if (current == null)
                _db.EmailSettings.Add(dto);
            else
            {
                current.SmtpServer = dto.SmtpServer;
                current.Port = dto.Port;
                current.SenderEmail = dto.SenderEmail;
                current.SenderPassword = dto.SenderPassword;
                current.EnableSsl = dto.EnableSsl;
                current.IsEnabled = dto.IsEnabled;
            }

            await _db.SaveChangesAsync();
            return Ok(dto);
        }

        // ✅ اختبار الإرسال
        [HttpPost("test")]
        public async Task<IActionResult> TestEmail(string to)
        {
            var success = await _emailService.SendEmailAsync(to, "Test Email", "<h3>Email configuration is working ✅</h3>");
            if (!success) return BadRequest("Failed to send test email. Check settings.");
            return Ok("Test email sent successfully.");
        }
    }
}
