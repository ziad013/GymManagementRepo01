using Microsoft.AspNetCore.Identity;
using MVC01.Entities.Identity;

namespace MVC01.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static class IdentitySeedingData
        {
            public static async Task SeedIdentityAsync(
                UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager,
                ILogger logger)
            {
                if (!roleManager.Roles.Any())
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!userManager.Users.Any())
                {
                    var superAdmin = new ApplicationUser
                    {
                        FirstName = "Ziad",
                        LastName = "Omran",
                        UserName = "ZiadOmran",
                        Email = "omranziad013@gmail.com",
                        PhoneNumber = "01014151868"
                    };

                    var admin = new ApplicationUser
                    {
                        FirstName = "Amira",
                        LastName = "Mohamed",
                        UserName = "AmiraMohamed",
                        Email = "AmiraMohamed@gmail.com",
                        PhoneNumber = "01014151877"
                    };

                    var admin02 = new ApplicationUser
                    {
                        FirstName = "Mariam",
                        LastName = "Shindy",
                        UserName = "MariamShindy",
                        Email = "Mariam.shindy411@gmail.com",
                        PhoneNumber = "01014151868"
                    };

                    var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                    var result01 = await userManager.CreateAsync(admin, "P@ssw0rd");
                    if (result01.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");

                    var result02 = await userManager.CreateAsync(admin02, "P@ssw0rd");
                    if (result02.Succeeded)
                        await userManager.AddToRoleAsync(admin02, "Admin");

                    logger.LogInformation("Users seeded successfully");
                }
            }
        }
    }
}
