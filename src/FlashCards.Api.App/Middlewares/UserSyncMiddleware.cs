using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Interfaces;
using System.Security.Claims;

namespace FlashCards.Api.App.Middlewares;

public class UserSyncMiddleware
{
    private readonly RequestDelegate _next;

    public UserSyncMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IUserRepository userRepository)
    {
        // Get authenticated user ID
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier) 
            ?? context.User.FindFirst("sub");

        if (userIdClaim?.Value != null && Guid.TryParse(userIdClaim.Value, out var userId))
        {
            // Check if user exists in API database
            var userExists = await userRepository.ExistsAsync(userId);
            if (!userExists)
            {
                // Create user with minimal info
                //var givenName = context.User.FindFirst(ClaimTypes.GivenName)?.Value ?? "User";
                //var surname = context.User.FindFirst(ClaimTypes.Surname)?.Value ?? "";
                var role = context.User.FindFirst(ClaimTypes.Role)?.Value ?? "Student";

                var newUser = new UserEntity
                {
                    Id = userId,
                    GivenName = "Jozo",
                    Surname = "Mrkvicka",
                    Role = role,
                    CreatorId = userId
                };

                await userRepository.InsertAsync(newUser);
            }
        }

        await _next(context);
    }
}