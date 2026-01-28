using FlashCards.IdentityProvider.BL.Models;
using FlashCards.IdentityProvider.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace FlashCards.IdentityProvider.App.Seeds;

public class IdentityDbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUserEntity>>();

        var testUsers = new[]
        {
            new
            {
                UserName = "admin",
                Email = "admin@local",
                Password = "admin",
                Role = "admin",
                Subject = Guid.NewGuid().ToString()
            },
            new
            {
                UserName = "user",
                Email = "user@local",
                Password = "user",
                Role = "user",
                Subject = Guid.NewGuid().ToString()
            }
        };

        foreach (var testUser in testUsers)
        {
            // Check if user already exists
            var existingUser = await userManager.FindByNameAsync(testUser.UserName);
            if (existingUser is null)
            {
                var appUser = new AppUserEntity
                {
                    Id = Guid.NewGuid(),
                    UserName = testUser.UserName,
                    Email = testUser.Email,
                    EmailConfirmed = true,
                    Active = false,
                    Subject = testUser.Subject
                };

                var result = await userManager.CreateAsync(appUser, testUser.Password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(appUser, testUser.Role);
                    await userManager.AddClaimAsync(appUser, new System.Security.Claims.Claim("role", testUser.Role));
                }
            }
        }
    }
}