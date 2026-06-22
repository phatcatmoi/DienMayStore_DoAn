using DienMayStore.Models;
using Microsoft.AspNetCore.Identity;

namespace DienMayStore.Data
{
    public static class DbInitializer
    {
        public static async Task SeedDataAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("Customer"))
            {
                await roleManager.CreateAsync(new IdentityRole("Customer"));
            }

            string adminPhone = "0900000000";

            var admin = await userManager.FindByNameAsync(adminPhone);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminPhone,
                    PhoneNumber = adminPhone,
                    FullName = "Quản trị viên",
                    Address = "Hồ Chí Minh",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(admin, "Admin@123");

                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}