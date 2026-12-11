using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC01.Contexts;
using MVC01.DataSeeding;
using MVC01.Entities.Identity;
using static MVC01.DataSeeding.IdentityDataSeeding;

namespace MVC01.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

           
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation("Apply {Count} migrations", pending.Count);
                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.SeedAsync(dbContext, seedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await IdentitySeedingData.SeedIdentityAsync(userManager, roleManager, logger);
        }
    }
}
