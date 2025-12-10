using FlashCards.Common.Objects.Models.Resources.Texts;
using FluentValidation;

namespace FlashCards.Common.Objects.Models.CardCollection;

public record CardCollectionUpdateModel: IWithId
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required DateTime CardsStartTime { get; set; }
    public required DateTime CardsEndTime { get; set; }
    public required Guid CreatorId { get; set; }
}

public class CardCollectionUpdateModelValidator : AbstractValidator<CardCollectionUpdateModel>
{
    public CardCollectionUpdateModelValidator()
    {
        const int titleMinimumLength = 3;
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage(CardCollectionModelResources.Title_Required_ErrorMessage)
            .MinimumLength(titleMinimumLength)
            .WithMessage(string.Format(CardCollectionModelResources.Title_MinimumLength_ErrorMessage, titleMinimumLength));
    }
}