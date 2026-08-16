using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Interfaces;
using Asset_Management_System_WebAPI.Repositories;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Asset_Management_System_WebAPI.Services;
using Asset_Management_System_WebAPI.UnitOfWork;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

var app = builder.Build();

// Swagger



    app.UseSwagger();
    app.UseSwaggerUI();

app.MapControllers();

app.Run();
