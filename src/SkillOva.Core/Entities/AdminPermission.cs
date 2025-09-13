namespace SkillOva.Core.Entities
{
    public class AdminPermission
    {
        public int Id { get; set; }
        public string AdminId { get; set; } = string.Empty;
        public ApplicationUser Admin { get; set; } = null!;

        public bool CanManageCourses { get; set; } = false;
        public bool CanManageCategories { get; set; } = false;
        public bool CanManageCoupons { get; set; } = false;
        public bool CanManageUsers { get; set; } = false;
        public bool CanViewReports { get; set; } = false;
        public bool CanEditSettings { get; set; } = false;
    }
}
