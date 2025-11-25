using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Domain.Repositories;
using WebApplication1.Infrastructure.Persistence;
using WebApplication1.Infrastructure.Identity;
using WebApplication1.Infrastructure.Repositories;

namespace WebApplication1.Infrastructure.ServiceRegistration
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Configure DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // 2. Configure Identity
            services.AddIdentityCore<ApplicationUser>(options => { })
                  .AddRoles<ApplicationRole>()
                  .AddEntityFrameworkStores<AppDbContext>();

            // 3. Register Repositories and Unit of Work
            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
