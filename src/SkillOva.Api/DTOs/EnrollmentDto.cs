namespace SkillOva.Api.DTOs
{
    public class EnrollmentDto
    {
        public int CourseId { get; set; }
        public string UserId { get; set; } = string.Empty; // IdentityUser.Id نوعه string
        public DateTime ExpiryDate { get; set; }
    }
}
