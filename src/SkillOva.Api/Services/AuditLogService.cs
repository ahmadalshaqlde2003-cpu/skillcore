using SkillOva.Api.Data;
using SkillOva.Core.Entities;
using System.Security.Claims;

namespace SkillOva.Api.Services
{
    public class AuditLogService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _http;

        public AuditLogService(ApplicationDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        public async Task LogAsync(string action, string entityName, string entityId)
        {
            var user = _http.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
            var userName = user?.Identity?.Name ?? "system";
            var ip = _http.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "unknown";

            var log = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                UserName = userName,
                IPAddress = ip,
                Admin = user?.IsInRole("Admin") == true || user?.IsInRole("SuperAdmin") == true ? userName : string.Empty
            };

            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }
    }
}
