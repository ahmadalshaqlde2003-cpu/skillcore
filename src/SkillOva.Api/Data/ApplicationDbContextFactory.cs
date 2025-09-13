using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SkillOva.Api.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // نفس الاتصال اللي في appsettings.json
            optionsBuilder.UseSqlServer(
                "Server=.;Database=SkillOvaDB;Trusted_Connection=True;TrustServerCertificate=True",
                sql => sql.MigrationsAssembly("SkillOva.Api")
            );

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
