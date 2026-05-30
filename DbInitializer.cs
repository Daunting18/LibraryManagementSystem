using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
namespace LibraryManagementSystem
{
    public class DbInitializer
    {
        public static async Task SeedUsersAndAdmin(IServiceProvider serviceProvide)
        {
            var RoleManager = serviceProvide.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = serviceProvide.GetRequiredService<UserManager<Member>>();


            if (!await RoleManager.RoleExistsAsync("Admin"))
                await RoleManager.CreateAsync(new IdentityRole("Admin"));
            if (!await RoleManager.RoleExistsAsync("User"))
                await RoleManager.CreateAsync(new IdentityRole("User"));

            var adminEmail = "daunting18@gmail.com";
            var FullName = "Daunting Servantes";
            var adminUserName = "Daunting18";
            DateTime now = DateTime.UtcNow;
            var adminUser = await UserManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new Member
                {
                    UserName = adminUserName,
                    FullName = FullName,
                    Email = adminEmail,
                    PhoneNumber = null,
                    MemberSince = now,
                    EmailConfirmed = true
                };

                await UserManager.CreateAsync(newAdmin, "Daunting18!");
                await UserManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }
    }
}
