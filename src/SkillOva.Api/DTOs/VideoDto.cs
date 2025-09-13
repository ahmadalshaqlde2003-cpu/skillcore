namespace SkillOva.Api.DTOs
{
    public class VideoDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // ✅ Google Drive
        public string FileId { get; set; } = string.Empty;
        public string ViewLink { get; set; } = string.Empty;

        // ✅ مجاني أو مدفوع
        public bool IsFree { get; set; } = false;

        // ✅ ربطه بالكورس
        public int CourseId { get; set; }
    }
}
