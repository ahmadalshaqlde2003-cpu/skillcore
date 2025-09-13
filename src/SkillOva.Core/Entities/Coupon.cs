namespace SkillOva.Core.Entities
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int DiscountPercent { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;

        public string CreatedByUserId { get; set; } = string.Empty;
        public ApplicationUser? CreatedBy { get; set; }

        // كوبون خاص بكورس محدد
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
    }
}
