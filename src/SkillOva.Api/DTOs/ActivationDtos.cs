namespace SkillOva.Api.DTOs
{
    public class ActivationCodeGenerateDto
    {
        public int CourseId { get; set; }
        public int Quantity { get; set; } = 1;         // للدفعات
        public DateTime ExpiryDate { get; set; }
    }

    public class ActivationCodeRedeemDto
    {
        public string Code { get; set; } = "";         // 7 chars
    }
}
