using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillOva.Core.Entities;

namespace SkillOva.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // جداول موجودة سابقاً
        public DbSet<Course> Courses { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<CashReceipt> CashReceipts { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<EmailSetting> EmailSettings { get; set; }

        // ✅ الجداول الجديدة
        public DbSet<Video> Videos { get; set; }
        public DbSet<AdminPermission> AdminPermissions { get; set; }
        public DbSet<FAQ> FAQs { get; set; }
        public DbSet<FileResource> FileResources { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 🔹 تكوين العلاقة الهرمية بين الأقسام
            builder.Entity<Category>()
                .HasMany(c => c.Children)
                .WithOne(c => c.Parent)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
