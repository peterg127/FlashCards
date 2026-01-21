using Duende.IdentityServer.Test;
using Duende.IdentityServer.Validation;
using Duende.IdentityModel;
using Duende.IdentityServer.Models;
using FlashCards.IdentityProvider.BL.Facades;

namespace Flashcards.IdentityProvider.App.Services;

public class ResourceOwnerPasswordValidator : IResourceOwnerPasswordValidator
{
    private readonly IAppUserFacade appUserFacade;
    private readonly TestUserStore? testUserStore;

    public ResourceOwnerPasswordValidator(IAppUserFacade appUserFacade, TestUserStore? testUserStore = null)
    {
        this.appUserFacade = appUserFacade;
        this.testUserStore = testUserStore;
    }

    public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
    {
        // First, try to validate against database users
        var areCredentialsValid = await appUserFacade.ValidateCredentialsAsync(context.UserName, context.Password);

        if (areCredentialsValid)
        {
            var userId = await appUserFacade.GetUserIdByUserNameAsync(context.UserName);
            context.Result = new GrantValidationResult(userId.ToString(), OidcConstants.AuthenticationMethods.Password);
            return;
        }

        // Fall back to in-memory test users (dev/test only)
        if (testUserStore != null && testUserStore.ValidateCredentials(context.UserName, context.Password))
        {
            var user = testUserStore.FindByUsername(context.UserName);
            context.Result = new GrantValidationResult(user.SubjectId, OidcConstants.AuthenticationMethods.Password, user.Claims);
            return;
        }

        // Authentication failed
        context.Result = new GrantValidationResult(TokenRequestErrors.InvalidGrant, "Invalid credentials");
    }
}
