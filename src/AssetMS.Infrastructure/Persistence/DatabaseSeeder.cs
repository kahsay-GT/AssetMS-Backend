using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using Microsoft.AspNetCore.Identity;using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AssetMS.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            await db.Database.MigrateAsync();
            await SeedRolesAsync(roleManager, logger);
            await SeedUsersAsync(userManager, logger);
            await SeedPermissionsAsync(db, logger);
            await SeedRolePermissionsAsync(db, roleManager, logger);
            await SeedOrganizationUnitsAsync(db, logger);
            await SeedCategoriesAsync(db, logger);
            await SeedAssetsAsync(db, userManager, logger);
            logger.LogInformation("Database seeded successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }

    private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager, ILogger logger)
    {
        string[] roles = { "Administrator", "Manager", "Viewer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new ApplicationRole(role) { Description = $"{role} role" });
                logger.LogInformation("Created role: {Role}", role);
            }
        }
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, ILogger logger)
    {
        var users = new[]
        {
            (Email: "admin@raras.com", Password: "Admin@1234", FirstName: "System", LastName: "Admin", Role: "Administrator"),
            (Email: "manager@raras.com", Password: "Manager@1234", FirstName: "Asset", LastName: "Manager", Role: "Manager"),
            (Email: "viewer@raras.com", Password: "Viewer@1234", FirstName: "Asset", LastName: "Viewer", Role: "Viewer"),
        };

        foreach (var (email, password, firstName, lastName, role) in users)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                    logger.LogInformation("Created user: {Email} with role {Role}", email, role);
                }
                else
                {
                    logger.LogWarning("Failed to create user {Email}: {Errors}", email,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private static async Task SeedOrganizationUnitsAsync(ApplicationDbContext db, ILogger logger)
    {
        if (await db.OrganizationUnits.AnyAsync()) return;

        var headOffice = new OrganizationUnit { Name = "Head Office", Code = "HO", Description = "Main headquarters", IsActive = true };
        var regional = new OrganizationUnit { Name = "Regional Office", Code = "RO", Description = "Regional operations", IsActive = true };

        db.OrganizationUnits.AddRange(headOffice, regional);
        await db.SaveChangesAsync();

        var finance = new OrganizationUnit { Name = "Finance", Code = "HO-FIN", ParentId = headOffice.Id, IsActive = true };
        var hr = new OrganizationUnit { Name = "Human Resources", Code = "HO-HR", ParentId = headOffice.Id, IsActive = true };
        var it = new OrganizationUnit { Name = "Information Technology", Code = "HO-IT", ParentId = headOffice.Id, IsActive = true };
        var ops = new OrganizationUnit { Name = "Operations", Code = "RO-OPS", ParentId = regional.Id, IsActive = true };
        var sales = new OrganizationUnit { Name = "Sales", Code = "RO-SALES", ParentId = regional.Id, IsActive = true };

        db.OrganizationUnits.AddRange(finance, hr, it, ops, sales);
        await db.SaveChangesAsync();

        var infra = new OrganizationUnit { Name = "Infrastructure", Code = "HO-IT-INF", ParentId = it.Id, IsActive = true };
        var softDev = new OrganizationUnit { Name = "Software Development", Code = "HO-IT-DEV", ParentId = it.Id, IsActive = true };

        db.OrganizationUnits.AddRange(infra, softDev);
        await db.SaveChangesAsync();

        logger.LogInformation("Seeded organization units.");
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext db, ILogger logger)
    {
        if (await db.AssetCategories.AnyAsync()) return;

        var categories = new[]
        {
            new AssetCategory { Name = "Computer", Description = "Desktop computers", IsActive = true },
            new AssetCategory { Name = "Laptop", Description = "Portable computers", IsActive = true },
            new AssetCategory { Name = "Server", Description = "Server hardware", IsActive = true },
            new AssetCategory { Name = "Network Equipment", Description = "Routers, switches, access points", IsActive = true },
            new AssetCategory { Name = "Furniture", Description = "Office furniture", IsActive = true },
            new AssetCategory { Name = "Vehicle", Description = "Company vehicles", IsActive = true },
            new AssetCategory { Name = "Office Equipment", Description = "Printers, scanners, etc.", IsActive = true },
            new AssetCategory { Name = "Software", Description = "Software licenses", IsActive = true },
            new AssetCategory { Name = "Other", Description = "Miscellaneous assets", IsActive = true }
        };

        db.AssetCategories.AddRange(categories);
        await db.SaveChangesAsync();
        logger.LogInformation("Seeded asset categories.");
    }

    private static async Task SeedAssetsAsync(ApplicationDbContext db, UserManager<ApplicationUser> userManager, ILogger logger)
    {
        if (await db.Assets.AnyAsync()) return;

        var admin = await userManager.FindByEmailAsync("admin@raras.com");
        if (admin == null) return;

        var laptop = await db.AssetCategories.FirstAsync(c => c.Name == "Laptop");
        var computer = await db.AssetCategories.FirstAsync(c => c.Name == "Computer");
        var server = await db.AssetCategories.FirstAsync(c => c.Name == "Server");
        var network = await db.AssetCategories.FirstAsync(c => c.Name == "Network Equipment");
        var furniture = await db.AssetCategories.FirstAsync(c => c.Name == "Furniture");

        var it = await db.OrganizationUnits.FirstAsync(o => o.Code == "HO-IT");
        var finance = await db.OrganizationUnits.FirstAsync(o => o.Code == "HO-FIN");
        var infra = await db.OrganizationUnits.FirstAsync(o => o.Code == "HO-IT-INF");
        var dev = await db.OrganizationUnits.FirstAsync(o => o.Code == "HO-IT-DEV");
        var sales = await db.OrganizationUnits.FirstAsync(o => o.Code == "RO-SALES");

        var today = DateTime.UtcNow.ToString("yyyyMMdd");

        var assets = new[]
        {
            new Asset { AssetNumber = $"AST-{today}-00001", Name = "Dell Latitude 5540", CategoryId = laptop.Id, SerialNumber = "DL5540-001", Manufacturer = "Dell", Model = "Latitude 5540", PurchaseDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 1200.00m, Status = AssetStatusEnum.Assigned, OrganizationUnitId = dev.Id },
            new Asset { AssetNumber = $"AST-{today}-00002", Name = "HP EliteBook 840", CategoryId = laptop.Id, SerialNumber = "HP840-002", Manufacturer = "HP", Model = "EliteBook 840 G10", PurchaseDate = new DateTime(2024, 2, 20, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 1350.00m, Status = AssetStatusEnum.Assigned, OrganizationUnitId = finance.Id },
            new Asset { AssetNumber = $"AST-{today}-00003", Name = "Dell PowerEdge R750", CategoryId = server.Id, SerialNumber = "PE750-003", Manufacturer = "Dell", Model = "PowerEdge R750", PurchaseDate = new DateTime(2023, 6, 10, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 8500.00m, Status = AssetStatusEnum.Active, OrganizationUnitId = infra.Id },
            new Asset { AssetNumber = $"AST-{today}-00004", Name = "Cisco Catalyst 2960", CategoryId = network.Id, SerialNumber = "CISCO2960-004", Manufacturer = "Cisco", Model = "Catalyst 2960", PurchaseDate = new DateTime(2023, 3, 5, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 3200.00m, Status = AssetStatusEnum.Active, OrganizationUnitId = infra.Id },
            new Asset { AssetNumber = $"AST-{today}-00005", Name = "Standing Desk - Executive", CategoryId = furniture.Id, Manufacturer = "VariDesk", Model = "ProDesk 60", PurchaseDate = new DateTime(2024, 4, 1, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 650.00m, Status = AssetStatusEnum.Active, OrganizationUnitId = it.Id },
            new Asset { AssetNumber = $"AST-{today}-00006", Name = "HP Desktop ProDesk 600", CategoryId = computer.Id, SerialNumber = "HPPD600-006", Manufacturer = "HP", Model = "ProDesk 600 G9", PurchaseDate = new DateTime(2023, 11, 15, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 950.00m, Status = AssetStatusEnum.UnderMaintenance, OrganizationUnitId = sales.Id },
            new Asset { AssetNumber = $"AST-{today}-00007", Name = "MacBook Pro 14\" M3", CategoryId = laptop.Id, SerialNumber = "MBPM3-007", Manufacturer = "Apple", Model = "MacBook Pro 14\" M3", PurchaseDate = new DateTime(2024, 3, 12, 0, 0, 0, DateTimeKind.Utc), PurchaseCost = 1999.00m, Status = AssetStatusEnum.InStorage, OrganizationUnitId = dev.Id },
        };

        db.Assets.AddRange(assets);
        await db.SaveChangesAsync();

        // Add history for the first asset
        var historyRecords = assets.Select(a => new AssetHistory
        {
            AssetId = a.Id,
            Action = AssetHistoryAction.Created,
            NewValue = $"Asset created: {a.Name}",
            PerformedById = admin.Id,
            Notes = "Initial seeded asset"
        }).ToList();

        db.AssetHistories.AddRange(historyRecords);
        await db.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} assets.", assets.Length);
    }

    // ── Permissions ────────────────────────────────────────────────────────────
    private static async Task SeedPermissionsAsync(ApplicationDbContext db, ILogger logger)
    {
        if (await db.Permissions.AnyAsync()) return;

        var permissions = Permissions.All.Select(p => new Permission
        {
            Name        = p.Name,
            DisplayName = p.DisplayName,
            Category    = p.Category,
            Description = p.Description
        }).ToList();

        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} permissions.", permissions.Count);
    }

    // ── Role → Permission default assignments ──────────────────────────────────
    private static async Task SeedRolePermissionsAsync(
        ApplicationDbContext db,
        RoleManager<ApplicationRole> roleManager,
        ILogger logger)
    {
        if (await db.RolePermissions.AnyAsync()) return;

        var allPerms = await db.Permissions.ToListAsync();

        // Administrator — all permissions
        var admin = await roleManager.FindByNameAsync("Administrator");
        if (admin != null)
        {
            db.RolePermissions.AddRange(allPerms.Select(perm =>
                new RolePermission { RoleId = admin.Id, PermissionId = perm.Id }));
        }

        // Manager — full asset/doc/org operations, no user/role/audit management
        var manager = await roleManager.FindByNameAsync("Manager");
        if (manager != null)
        {
            var names = new[]
            {
                Permissions.DashboardView,
                Permissions.OrganizationView, Permissions.OrganizationCreate, Permissions.OrganizationEdit,
                Permissions.AssetsView, Permissions.AssetsCreate, Permissions.AssetsEdit,
                Permissions.AssetsAssign, Permissions.AssetsArchive, Permissions.AssetsChangeStatus,
                Permissions.DocumentsView, Permissions.DocumentsUpload, Permissions.DocumentsDelete,
                Permissions.CategoriesView,
            };
            db.RolePermissions.AddRange(allPerms.Where(p => names.Contains(p.Name)).Select(perm =>
                new RolePermission { RoleId = manager.Id, PermissionId = perm.Id }));
        }

        // Viewer — read only
        var viewer = await roleManager.FindByNameAsync("Viewer");
        if (viewer != null)
        {
            var names = new[]
            {
                Permissions.DashboardView,
                Permissions.OrganizationView,
                Permissions.AssetsView,
                Permissions.DocumentsView,
                Permissions.CategoriesView,
            };
            db.RolePermissions.AddRange(allPerms.Where(p => names.Contains(p.Name)).Select(perm =>
                new RolePermission { RoleId = viewer.Id, PermissionId = perm.Id }));
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded role-permission assignments.");
    }
}
