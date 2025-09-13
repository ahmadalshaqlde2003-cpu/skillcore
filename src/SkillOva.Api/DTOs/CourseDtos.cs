namespace SkillOva.Api.DTOs
{
    public class CourseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }
}
