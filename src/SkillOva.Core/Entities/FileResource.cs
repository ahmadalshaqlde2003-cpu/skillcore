namespace SkillOva.Core.Entities
{
    public class FileResource
    {
        public int Id { get; set; }

        // ✅ اسم الملف (بدل Title)
        public string FileName { get; set; } = string.Empty;

        // ✅ Google Drive
        public string FileId { get; set; } = string.Empty;
        public string ViewLink { get; set; } = string.Empty;

        // ✅ ربطه بالكورس
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
    }
}
