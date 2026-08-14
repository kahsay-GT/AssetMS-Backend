using AssetMS.Application.Features.Assets.Commands;
using AssetMS.Application.Features.Auth.Commands;
using AssetMS.Application.Features.Categories.Commands;
using AssetMS.Application.Features.Dashboard;
using AssetMS.Application.Features.Documents.Commands;
using AssetMS.Application.Features.OrganizationUnits.Commands;
using AssetMS.Application.Features.Roles;
using AssetMS.Application.Features.Users.Commands;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Infrastructure.FileStorage;
using AssetMS.Infrastructure.Identity;
using AssetMS.Infrastructure.Persistence;
using AssetMS.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AssetMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // Identity
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        // Application services
        services.AddScoped<LoginCommand>();
        services.AddScoped<OrganizationUnitService>();
        services.AddScoped<AssetService>();
        services.AddScoped<DocumentService>();
        services.AddScoped<UserService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<RoleService>();

        return services;
    }
}
