using Asset_Management_System_WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_System_WebAPI.Extensions
{
    public static class DatabaseExtensions
    {
       
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AssetDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")
                ));

            return services;
        }
    }
}
