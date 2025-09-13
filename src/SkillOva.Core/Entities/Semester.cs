namespace SkillOva.Core.Entities
{
    public class Semester
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // مثل: الفصل الأول 2025
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
