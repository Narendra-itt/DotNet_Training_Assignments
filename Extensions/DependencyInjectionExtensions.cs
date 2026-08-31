using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Repositories;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Asset_Management_System_WebAPI.Services;
using Asset_Management_System_WebAPI.UnitOfWork;

namespace Asset_Management_System_WebAPI.Extensions
{
    public static class DependencyInjectionExtensions
    {
        // Registers repositories, unit of work, and application services.
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            // Repositories
            services.AddScoped<IAssetRepository, AssetRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAssetRequestRepository, AssetRequestRepository>();

            // Unit of Work
            services.AddScoped<IUnitOfWork, Asset_Management_System_WebAPI.UnitOfWork.UnitOfWork>();

            // Services
            services.AddScoped<IAssetService, AssetService>();
            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped<IAssignmentService, AssignmentService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}