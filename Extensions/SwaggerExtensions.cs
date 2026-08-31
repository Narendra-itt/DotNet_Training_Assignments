using Microsoft.OpenApi;

namespace Asset_Management_System_WebAPI.Extensions
{
    public static class SwaggerExtensions
    {
        // Configures Swagger with JWT Bearer authentication support.
        public static IServiceCollection AddSwaggerConfiguration(
            this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token"
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecuritySchemeReference(
                                "bearer",
                                document),
                            []
                        }
                    });
            });

            return services;
        }

     
        public static WebApplication UseSwaggerConfiguration(
            this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            return app;
        }
    }
}