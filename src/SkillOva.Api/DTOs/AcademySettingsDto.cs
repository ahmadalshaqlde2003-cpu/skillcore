namespace SkillOva.Api.DTOs
{
    public class AcademySettingsDto
    {
        public string AcademyName { get; set; } = "";
        public string Slogan { get; set; } = "";
        public string SupportEmail { get; set; } = "";
        public List<string> SupportPhones { get; set; } = new();
        public string WhatsApp { get; set; } = "";
    }
}
