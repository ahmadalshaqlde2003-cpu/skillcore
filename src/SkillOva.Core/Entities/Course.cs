namespace SkillOva.Core.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string? IconUrl { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // ✅ Google Drive Folders
        public string? DriveCourseFolderId { get; set; }
        public string? DriveVideosFolderId { get; set; }
        public string? DriveFilesFolderId { get; set; }

        public ICollection<Video> Videos { get; set; } = new List<Video>();
        public ICollection<FileResource> Files { get; set; } = new List<FileResource>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
