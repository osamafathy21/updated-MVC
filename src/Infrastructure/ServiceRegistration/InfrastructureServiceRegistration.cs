using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebApplication1.Infrastructure.Persistence;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;
using WebApplication1.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using WebApplication1.Infrastructure.Identity;

namespace WebApplication1.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );

            // Identity - registers authentication schemes and cookie handlers
            services.AddIdentity<ApplicationUser, ApplicationRole>(options => { })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            // Repositories + UoW
            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }

}
