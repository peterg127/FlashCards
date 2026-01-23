using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.Security.Claims;

namespace FlashCards.Web.App.Pages.Card;

public class CardEditPageStandaloneBase : ComponentBase
{
    [Parameter] public Guid CardId { get; set; }

    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected CardFacade CardFacade { get; set; } = null!;
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    protected CardUpdateModel? Card { get; set; }
    protected ICollection<CardCollectionListModel> UserCollections { get; set; } = new List<CardCollectionListModel>();
    protected string? ErrorMessage { get; set; }
    protected bool IsSubmitting { get; set; } = false;
    protected bool IsLoading { get; set; } = true;
    protected Guid CurrentUserId { get; set; } = Guid.Empty;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            // Get current user ID
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var userIdClaim = authState.User.FindFirst(ClaimTypes.NameIdentifier)
                ?? authState.User.FindFirst("sub");

            if (userIdClaim?.Value != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                CurrentUserId = userId;
            }

            // Load card details
            var detail = await CardFacade.GetByIdAsync(CardId);

            if (detail is null)
            {
                NavigationManager.NavigateTo("/cards");
                return;
            }

            Card = new CardUpdateModel
            {
                Id = detail.Id,
                QuestionType = detail.QuestionType,
                QuestionText = detail.QuestionText,
                QuestionImageUrl = detail.QuestionImageUrl,
                AnswerType = detail.AnswerType,
                CorrectAnswerText = detail.CorrectAnswerText,
                Description = detail.Description,
                CardCollectionId = detail.CardCollectionId,
            };

            // Load user's collections
            await LoadUserCollectionsAsync();

            IsLoading = false;
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load card: {ex.Message}";
            IsLoading = false;
        }
    }

    protected async Task LoadUserCollectionsAsync()
    {
        try
        {
            // Get all collections and filter to user's own collections
            var allCollections = await CardCollectionFacade.GetAllAsync(
                page: 1,
                pageSize: 100
            );

            UserCollections = allCollections
                .Where(c => c.CreatorId == CurrentUserId)
                .ToList();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load collections: {ex.Message}";
        }
    }

    protected async Task HandleValidSubmit()
    {
        if (Card is null)
            return;

        try
        {
            // Validation
            if (Card.QuestionType == CardQuestionType.Text && string.IsNullOrWhiteSpace(Card.QuestionText))
            {
                ErrorMessage = "Question text is required.";
                return;
            }

            if (Card.QuestionType == CardQuestionType.Image && string.IsNullOrWhiteSpace(Card.QuestionImageUrl))
            {
                ErrorMessage = "Image URL is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Card.CorrectAnswerText))
            {
                ErrorMessage = "Correct answer is required.";
                return;
            }

            if (Card.CardCollectionId == Guid.Empty)
            {
                ErrorMessage = "Please select a collection.";
                return;
            }

            IsSubmitting = true;
            ErrorMessage = null;

            // Update card via API
            await CardFacade.UpdateAsync(Card.Id, Card);

            // Navigate back to card detail
            NavigationManager.NavigateTo($"/cards/{CardId}");
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to save card: {ex.Message}";
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    protected void Cancel()
    {
        NavigationManager.NavigateTo($"/cards/{CardId}");
    }
}