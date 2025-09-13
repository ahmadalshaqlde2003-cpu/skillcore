namespace SkillOva.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }

        // اسم القسم
        public string Name { get; set; } = string.Empty;

        // وصف القسم (اختياري)
        public string? Description { get; set; }

        // صورة أو أيقونة تمثل القسم (اختياري)
        public string? IconUrl { get; set; }

        // لو ParentId = null → قسم رئيسي
        public int? ParentId { get; set; }
        public Category? Parent { get; set; }

        // الأقسام الفرعية التابعة
        public ICollection<Category> Children { get; set; } = new List<Category>();

        // الكورسات المرتبطة
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
