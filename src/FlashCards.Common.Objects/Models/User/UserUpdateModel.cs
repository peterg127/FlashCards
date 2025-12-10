using FlashCards.Common.Objects.Models.Resources.Texts;
using FluentValidation;

namespace FlashCards.Common.Objects.Models.User;

public record UserUpdateModel : IWithId
{
    public required Guid Id { get; set; } 
    public required string GivenName { get; set; }
    public required string Surname { get; set; }
    public string? PhotoUrl { get; set; }
    public required string Role { get; set; }
}

public class UserUpdateModelValidator : AbstractValidator<UserUpdateModel>
{
    public UserUpdateModelValidator()
    {
        const int nameMinimumLength = 2;
        RuleFor(x => x.GivenName)
            .NotEmpty()
            .WithMessage(UserModelResources.GivenName_Required_ErrorMessage)
            .MinimumLength(nameMinimumLength)
            .WithMessage(string.Format(UserModelResources.GivenName_MinimumLength_ErrorMessage, nameMinimumLength))
            .Matches("^[a-zA-ZÀ-ž]+$")
            .WithMessage(UserModelResources.GivenName_InvalidCharacters_ErrorMessage);

        RuleFor(x => x.Surname)
            .NotEmpty()
            .WithMessage(UserModelResources.Surname_Required_ErrorMessage)
            .MinimumLength(nameMinimumLength)
            .WithMessage(string.Format(UserModelResources.Surname_MinimumLength_ErrorMessage, nameMinimumLength))
            .Matches("^[a-zA-ZÀ-ž]+$")
            .WithMessage(UserModelResources.Surname_InvalidCharacters_ErrorMessage);

        const int roleMinimumLength = 3;
        RuleFor(x => x.Role)
            .NotEmpty()
            .WithMessage(UserModelResources.Role_Required_ErrorMessage)
            .MinimumLength(roleMinimumLength)
            .WithMessage(string.Format(UserModelResources.Role_MinimumLength_ErrorMessage, roleMinimumLength))
            .Matches("^[a-zA-ZÀ-ž]+$")
            .WithMessage(UserModelResources.Role_InvalidCharacters_ErrorMessage);

        RuleFor(x => x.PhotoUrl)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrEmpty(x.PhotoUrl))
            .WithMessage(UserModelResources.PhotoUrl_Invalid_ErrorMessage);
    }
}