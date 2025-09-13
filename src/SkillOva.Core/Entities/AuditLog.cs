namespace SkillOva.Core.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;

        // ✅ وقت العملية
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ✅ تفاصيل المستخدم
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;

        // ✅ لو العملية من إدمن
        public string Admin { get; set; } = string.Empty;
    }
}
