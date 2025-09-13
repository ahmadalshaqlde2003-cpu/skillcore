namespace SkillOva.Core.Entities
{
    public class SiteSetting
    {
        public int Id { get; set; }

        // إعدادات عامة
        public string LogoUrl { get; set; } = string.Empty;
        public string ThemeColor { get; set; } = "#000000";
        public string RegistrationPolicy { get; set; } = "Default";

        // إعدادات إضافية
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string Vision { get; set; } = string.Empty;
        public string Mission { get; set; } = string.Empty;
    }
}
