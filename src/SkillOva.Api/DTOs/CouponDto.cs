namespace SkillOva.Api.DTOs
{
    public class CouponDto
    {
        public string Code { get; set; } = string.Empty;
        public int DiscountPercent { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int CourseId { get; set; }
    }
}
