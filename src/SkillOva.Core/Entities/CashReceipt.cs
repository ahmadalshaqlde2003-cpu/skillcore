namespace SkillOva.Core.Entities
{
    public class CashReceipt
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // Cash, Bank, Online
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}
