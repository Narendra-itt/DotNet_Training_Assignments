using Asset_Management_System_WebAPI.Configurations;

namespace Asset_Management_System_WebAPI.Extensions
{
    public static class AuthenticationExtensions
    {
        // Configures JWT authentication for the application.
        public static IServiceCollection AddAuthenticationConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddJwtAuthentication(configuration);

            return services;
        }
    }
}
