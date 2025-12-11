using FlashCards.Common.Objects.Models.User;
using FlashCards.IdentityProvider.BL.Models;
using FlashCards.IdentityProvider.DAL.Entities;
using Riok.Mapperly.Abstractions;

namespace FlashCards.IdentityProvider.BL.Mappers;

[Mapper]
public partial class AppUserMapper
{
    public partial AppUserEntity ToEntity(AppUserCreateModel appUserCreateModel);

    public partial AppUserListModel ToListModel(AppUserEntity appUserEntity);
    public partial List<AppUserListModel> ToListModels(IEnumerable<AppUserEntity> appUserEntities);

    public partial AppUserDetailModel ToDetailModel(AppUserEntity appUserEntity);
}