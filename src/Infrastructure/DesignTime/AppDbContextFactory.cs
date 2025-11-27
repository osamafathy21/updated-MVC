using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using WebApplication1.Infrastructure.Persistence;

namespace WebApplication1.Infrastructure.DesignTime
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<AppDbContext>();

            // Use the same connection string as in appsettings.json
            builder.UseSqlServer("Server=OSAMA;Database=MVCC;Trusted_Connection=True;TrustServerCertificate=True");

            return new AppDbContext(builder.Options);
        }
    }
}