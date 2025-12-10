using System.Security.Claims;
using FlashCards.IdentityProvider.BL.Facades;
using FlashCards.IdentityProvider.BL.Mappers;
using FlashCards.IdentityProvider.BL.Models;
using FlashCards.IdentityProvider.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace FlashCards.IdentityProvider.BL.Facades;

public class AppUserClaimsFacade(
    UserManager<AppUserEntity> userManager,
    AppUserClaimMapper appUserClaimMapper)
    : IAppUserClaimsFacade
{
    public async Task<IEnumerable<AppUserClaimListModel>> GetAppUserClaimsByUserIdAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return new List<AppUserClaimListModel>();
        }
        else
        {
            var claims = await userManager.GetClaimsAsync(user);

            var roles = await userManager.GetRolesAsync(user);
            claims = [.. claims, .. roles.Select(role => new Claim("role", role))];

            return claims.Select(appUserClaimMapper.ToListModel);
        }
    }
}