using AssetMS.Domain.Entities;
using AssetMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AssetMS.Tests.Integration.Infrastructure;

/// <summary>
/// WebApplicationFactory that replaces the real PostgreSQL context with an
/// in-memory database so integration tests run without a database server.
/// </summary>
public class TestWebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the real DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            // Add in-memory database
            services.AddDbContext<ApplicationDbContext>(opts =>
                opts.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));

            // Seed minimal test data
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            db.Database.EnsureCreated();
            SeedTestData(db, userMgr, roleMgr).GetAwaiter().GetResult();
        });

        builder.UseEnvironment("Testing");
    }

    private static async Task SeedTestData(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userMgr,
        RoleManager<ApplicationRole> roleMgr)
    {
        foreach (var role in new[] { "Administrator", "Manager", "Viewer" })
        {
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new ApplicationRole(role));
        }

        var admin = new ApplicationUser
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            UserName = "admin@test.com",
            Email = "admin@test.com",
            FirstName = "Test",
            LastName = "Admin",
            EmailConfirmed = true,
            IsActive = true
        };

        if (await userMgr.FindByEmailAsync(admin.Email) == null)
        {
            await userMgr.CreateAsync(admin, "Admin@1234");
            await userMgr.AddToRoleAsync(admin, "Administrator");
        }

        // Seed one org unit and one category
        if (!db.OrganizationUnits.Any())
        {
            db.OrganizationUnits.Add(new Domain.Entities.OrganizationUnit
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000010"),
                Name = "Head Office",
                Code = "HO",
                IsActive = true
            });
        }

        if (!db.AssetCategories.Any())
        {
            db.AssetCategories.Add(new Domain.Entities.AssetCategory
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000020"),
                Name = "Laptop",
                IsActive = true
            });
        }

        await db.SaveChangesAsync();
    }
}
