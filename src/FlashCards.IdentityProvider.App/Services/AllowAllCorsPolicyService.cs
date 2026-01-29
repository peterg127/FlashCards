using Duende.IdentityServer.Services;

namespace FlashCards.IdentityProvider.App.Services;

public sealed class AllowAllCorsPolicyService : ICorsPolicyService
{
    public Task<bool> IsOriginAllowedAsync(string origin)
        => Task.FromResult(true);
}