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
                profileIdentityResources.UserClaims.Add("role");

                return new IdentityResource[]
                {
                    new IdentityResources.OpenId(),
                    profileIdentityResources,
                    new IdentityResources.Email()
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
                    UserClaims = { JwtClaimTypes.Role, "username" }
                }
            };

        public static IEnumerable<Client> Clients =>
            new Client[]
            {
                // For Testing/Postman (Resource Owner Password)
                new Client
                {
                    ClientName = "Interactive Client",
                    ClientId = "interactive",
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
                        IdentityServerConstants.StandardScopes.OfflineAccess,
                        "flashcardsapi"
                    },
                    AllowOfflineAccess = true
                },

                // For Blazor WebAssembly Client (Updated Port)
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
                        //"https://localhost:7048/authentication/login-callback",
                        "https://app-iw5-2025-team-247112-web-g4era9cebhcqadad.swedencentral-01.azurewebsites.net/authentication/login-callback"
                    },
                    PostLogoutRedirectUris =
                    {
                        //"https://localhost:7048/authentication/logout-callback",
                        "https://app-iw5-2025-team-247112-web-g4era9cebhcqadad.swedencentral-01.azurewebsites.net/authentication/logout-callback"
                    },
                    AllowedCorsOrigins =
                    {
                        //"https://localhost:7048",
                        "https://app-iw5-2025-team-247112-web-g4era9cebhcqadad.swedencentral-01.azurewebsites.net/"
                    },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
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