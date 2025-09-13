namespace SkillOva.Api.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Specialty { get; set; } = ""; // بدل Major
        public string Phone { get; set; } = "";     // بدل PhoneNumberAlt
    }

    public class LoginDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
