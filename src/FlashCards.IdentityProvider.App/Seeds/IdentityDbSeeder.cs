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
                Id = Guid.Parse("7A0F45DE-42DF-4AF0-9FC1-BFF9CA0D2235"),
                UserName = "admin",
                Email = "admin@local",
                Password = "admin",
                Role = "admin",
                Subject = Guid.NewGuid().ToString()
            },
            new
            {
                Id = Guid.Parse("BD2B874C-D0BB-4AFF-A942-08DE5E96E601"),
                UserName = "adam_white",
                Email = "user@local",
                Password = "User123",
                Role = "user",
                Subject = Guid.NewGuid().ToString()
            },
            new
            {
                Id = Guid.Parse("CA6E83A9-50F5-45AC-A941-08DE5E96E601"),
                UserName = "jack_black",
                Email = "user@local",
                Password = "User123",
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
                    Id = testUser.Id,
                    UserName = testUser.UserName,
                    Email = testUser.Email,
                    EmailConfirmed = true,
                    Active = true,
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