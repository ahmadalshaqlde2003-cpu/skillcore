namespace SkillOva.Core.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryDate { get; set; }
        public int? CouponId { get; set; }
        public Coupon? Coupon { get; set; }
    }
}
