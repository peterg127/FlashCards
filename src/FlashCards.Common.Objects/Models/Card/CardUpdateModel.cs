using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Resources.Texts;
using FluentValidation;

namespace FlashCards.Common.Objects.Models.Card;

public record CardUpdateModel
{
    public required Guid Id { get; set; }
    public required CardQuestionType QuestionType { get; set; }
    public string? QuestionText { get; set; }
    public string? QuestionImageUrl { get; set; }
    public required CardAnswerType AnswerType { get; set; }
    public string? CorrectAnswerText { get; set; }
    public string? Description { get; set; }
    public required Guid CardCollectionId { get; set; }
}

public class CardUpdateModelValidator : AbstractValidator<CardUpdateModel>
{
    public CardUpdateModelValidator()
    {
        const int questionMinimumLength = 5;
        RuleFor(x => x.QuestionText)
            .NotEmpty()
            .When(x => x.QuestionType == CardQuestionType.Text)
            .WithMessage(CardModelResources.QuestionText_Required_ErrorMessage)
            .MinimumLength(questionMinimumLength)
            .When(x => x.QuestionType == CardQuestionType.Text)
            .WithMessage(String.Format(CardModelResources.QuestionText_MinimumLenght_ErrorMessage, questionMinimumLength));

        RuleFor(x => x.QuestionImageUrl)
            .NotEmpty()
            .When(x => x.QuestionType == CardQuestionType.Image)
            .WithMessage(CardModelResources.QuestionImageUrl_Required_ErrorMessage)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .When(x => x.QuestionType == CardQuestionType.Image && !string.IsNullOrEmpty(x.QuestionImageUrl))
            .WithMessage(CardModelResources.QuestionImageUrl_Invalid_ErrorMessage);

        RuleFor(x => x.CorrectAnswerText)
            .NotEmpty()
            .When(x => x.AnswerType == CardAnswerType.Text)
            .WithMessage(CardModelResources.CorrectAnswerText_Required_ErrorMessage);
    }
}