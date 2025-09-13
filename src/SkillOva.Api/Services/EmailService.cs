using System.Net;
using System.Net.Mail;
using SkillOva.Api.Data;
using SkillOva.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace SkillOva.Api.Services
{
    public class EmailService
    {
        private readonly ApplicationDbContext _db;

        public EmailService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            var settings = await _db.EmailSettings.FirstOrDefaultAsync();
            if (settings == null || !settings.IsEnabled)
                return false; // البريد معطل

            try
            {
                var client = new SmtpClient(settings.SmtpServer, settings.Port)
                {
                    Credentials = new NetworkCredential(settings.SenderEmail, settings.SenderPassword),
                    EnableSsl = settings.EnableSsl
                };

                var mail = new MailMessage(settings.SenderEmail, to, subject, body)
                {
                    IsBodyHtml = true
                };

                await client.SendMailAsync(mail);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
