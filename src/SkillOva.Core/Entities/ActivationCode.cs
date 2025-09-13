namespace SkillOva.Core.Entities
{
    public class ActivationCode
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal Discount { get; set; } = 0;
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; } = false;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int CreatedByAdminId { get; set; }
        public ApplicationUser
 CreatedByAdmin
        { get; set; } = null!;
    }
}
