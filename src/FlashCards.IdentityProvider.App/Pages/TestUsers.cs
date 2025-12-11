using System.Security.Claims;
using Duende.IdentityModel;
using Duende.IdentityServer.Test;

namespace FlashCards.IdentityProvider.App
{
    // Simple in-memory test users for local/dev only.
    public static class TestUsers
    {
        public static List<TestUser> Users { get; } = new()
        {
            new TestUser
            {
                SubjectId = "1",
                Username = "admin",
                Password = "P@ssw0rd!",
                Claims =
                {
                    new Claim(JwtClaimTypes.Name, "Admin User"),
                    new Claim(JwtClaimTypes.Email, "admin@local"),
                    new Claim(JwtClaimTypes.Subject, "1"),
                    new Claim(JwtClaimTypes.Role, "admin")
                }
            },
            new TestUser
            {
                SubjectId = "2",
                Username = "user",
                Password = "P@ssw0rd!",
                Claims =
                {
                    new Claim(JwtClaimTypes.Name, "Regular User"),
                    new Claim(JwtClaimTypes.Email, "user@local"),
                    new Claim(JwtClaimTypes.Subject, "2"),
                    new Claim(JwtClaimTypes.Role, "user")
                }
            }
        };
    }
}