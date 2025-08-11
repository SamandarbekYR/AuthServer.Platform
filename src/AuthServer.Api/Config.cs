using Duende.IdentityServer.Models;

namespace AuthServer.Api;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources => new IdentityResource[]
    {
        new IdentityResources.OpenId(),
        new IdentityResources.Profile()
    };

    public static IEnumerable<ApiScope> ApiScopes => new[]
    {
        new ApiScope("api1", "Main API")
    };

    public static IEnumerable<Client> Clients => new[]
    {
        new Client
        {
            ClientId = "admin_app",
            ClientName = "Admin Panel",
            AllowedGrantTypes = GrantTypes.Code,
            RequirePkce = true,
            RequireClientSecret = false,                 // SPA bo‘lsa
            RedirectUris = { "https://localhost:5002/signin-oidc" },
            PostLogoutRedirectUris = { "https://localhost:5002/signout-callback-oidc" },
            AllowedCorsOrigins = { "https://localhost:5002" },
            AllowedScopes = { "openid", "profile", "api1" },
            AllowAccessTokensViaBrowser = true
        }
    };
}
