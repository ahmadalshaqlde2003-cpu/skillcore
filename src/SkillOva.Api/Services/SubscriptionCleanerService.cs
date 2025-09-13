using Microsoft.EntityFrameworkCore;
using SkillOva.Api.Data;

namespace SkillOva.Api.Services
{
    public class SubscriptionCleanerService : BackgroundService
    {
        private readonly IServiceProvider _provider;
        private readonly ILogger<SubscriptionCleanerService> _logger;

        public SubscriptionCleanerService(IServiceProvider provider, ILogger<SubscriptionCleanerService> logger)
        {
            _provider = provider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var now = DateTime.UtcNow;

                // تعطيل الاشتراكات المنتهية
                var expiredSubs = await db.Enrollments.Where(e => e.ExpiryDate < now).ToListAsync();
                db.Enrollments.RemoveRange(expiredSubs);

                // تنظيف الكوبونات المنتهية
                var expiredCoupons = await db.Coupons.Where(c => c.ExpiryDate < now).ToListAsync();
                db.Coupons.RemoveRange(expiredCoupons);

                await db.SaveChangesAsync();

                _logger.LogInformation("✅ SubscriptionCleaner ran at: {time}", now);

                await Task.Delay(TimeSpan.FromHours(24), stoppingToken); // يشتغل مرة يومياً
            }
        }
    }
}
