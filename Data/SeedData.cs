using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StockFlow.Models;
namespace StockFlow.Data;
public static class SeedData {
    public static async Task InitializeAsync(IServiceProvider provider, IConfiguration config, IWebHostEnvironment env) {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        // Starter schema only; switch to migrations before deploying a real system.
        await db.Database.EnsureCreatedAsync();
        foreach (var role in new[] { "Admin", "Staff" })
            if (!await roles.RoleExistsAsync(role)) Check(await roles.CreateAsync(new IdentityRole(role)));
        if (!await users.IsInRoleAsyncSafe("Admin")) {
            var email = config["Seed:AdminEmail"] ?? throw new InvalidOperationException("Set Seed:AdminEmail.");
            var password = config["Seed:AdminPassword"];
            if (string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("Set Seed:AdminPassword using dotnet user-secrets before first run.");
            var admin = await users.FindByEmailAsync(email);
            if (admin != null) throw new InvalidOperationException("Admin email already exists without Admin role. Review database setup.");
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            Check(await users.CreateAsync(admin, password));
            Check(await users.AddToRoleAsync(admin, "Admin"));
        }
        if (env.IsDevelopment() && config.GetValue<bool>("Seed:DemoProducts") && !await db.Products.AnyAsync()) {
            var products = new[] {
                new Product { Sku="ELE-001", Name="Wireless Mouse", Category="Electronics", CostPrice=1800, SalePrice=2500, Quantity=24, ReorderLevel=5 },
                new Product { Sku="ELE-002", Name="USB-C Cable", Category="Electronics", CostPrice=650, SalePrice=1100, Quantity=4, ReorderLevel=5 },
                new Product { Sku="OFF-001", Name="A5 Notebook", Category="Stationery", CostPrice=250, SalePrice=450, Quantity=40, ReorderLevel=10 },
                new Product { Sku="OFF-002", Name="Desk Organizer", Category="Stationery", CostPrice=900, SalePrice=1450, Quantity=12, ReorderLevel=3 }
            };
            db.Products.AddRange(products);
            db.StockMovements.AddRange(products.Select(p => new StockMovement { Product=p, Change=p.Quantity, Balance=p.Quantity, Reason="Opening demo stock", Actor="System" }));
            await db.SaveChangesAsync();
        }
    }
    private static async Task<bool> IsInRoleAsyncSafe(this UserManager<IdentityUser> users, string role) => (await users.GetUsersInRoleAsync(role)).Count > 0;
    private static void Check(IdentityResult result) { if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description))); }
}
