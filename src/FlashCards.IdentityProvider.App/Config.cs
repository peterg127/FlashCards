using System.Security.Claims;
using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace FlashCards.IdentityProvider.App
{
    public static class Config
    {
        public static IEnumerable<IdentityResource> IdentityResources
        {
            get
            {
                var profileIdentityResources = new IdentityResources.Profile();
                profileIdentityResources.UserClaims.Add("username");

                return new IdentityResource[]
                {
                    new IdentityResources.OpenId(),
                    profileIdentityResources
                };
            }
        }

        public static IEnumerable<ApiResource> ApiResources =>
            new ApiResource[]
            {
                new ApiResource("flashcardsapi", "FlashCards API")
                {
                    Scopes = { "flashcardsapi" },
                    UserClaims = { JwtClaimTypes.Role }
                }
            };

        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
                new ApiScope("flashcardsapi", "FlashCards API")
                {
                    UserClaims = { JwtClaimTypes.Role }
                }
            };

        public static IEnumerable<Client> Clients =>
            new Client[]
            {
                // For Blazor WebAssembly Client
                new Client
                {
                    ClientName = "FlashCards Web Client",
                    ClientId = "flashcardsweb",
                    AllowedGrantTypes = GrantTypes.Code,
                    RequirePkce = true,
                    RequireClientSecret = false,
                    AllowAccessTokensViaBrowser = true,
                    RedirectUris =
                    {
                        "https://localhost:7175/authentication/login-callback"
                    },
                    PostLogoutRedirectUris =
                    {
                        "https://localhost:7175"
                    },
                    AllowedCorsOrigins =
                    {
                        "https://localhost:7175"
                    },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "flashcardsapi"
                    },
                    AllowOfflineAccess = true
                },

                // For Backend-to-Backend Communication
                new Client
                {
                    ClientName = "FlashCards Backend Client",
                    ClientId = "flashcardsbackend",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets =
                    {
                        new Secret("backend-secret".Sha256())
                    },
                    AllowedScopes = { "flashcardsapi" }
                }
            };
    }
}