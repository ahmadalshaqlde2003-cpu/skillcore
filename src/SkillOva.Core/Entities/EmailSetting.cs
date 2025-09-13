namespace SkillOva.Core.Entities
{
    public class EmailSetting
    {
        public int Id { get; set; }
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderPassword { get; set; } = string.Empty; // يفضل نخزنها مشفرة
        public bool EnableSsl { get; set; } = true;
        public bool IsEnabled { get; set; } = false; // ممكن SuperAdmin يعطله
    }
}
