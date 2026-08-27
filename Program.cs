using Asset_Management_System_WebAPI.Configurations;
using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Repositories;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Asset_Management_System_WebAPI.Services;
using Asset_Management_System_WebAPI.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Asset_Management_System_WebAPI.Middleware;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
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
                new OpenApiSecuritySchemeReference("bearer", document),
                []
            }
        });
});
// Database
builder.Services.AddDbContext<AssetDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Repositories
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAssetRequestRepository, AssetRequestRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IAuthService, AuthService>();


//JWT CONFIGRATURATION
builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

//app.UseCors("AllowAngular");


app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// Swagger
app.UseSwagger();
    app.UseSwaggerUI();

app.MapControllers();

app.Run();
