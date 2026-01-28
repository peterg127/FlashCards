using System.Threading.Tasks;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.JSInterop;
using System.Security.Claims;
using FlashCards.Web.BL;

namespace FlashCards.Web.App.Pages.Card
{
    public class CardManagementPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
        [Inject] protected CardFacade CardFacade { get; set; } = null!;
        [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;
        [Inject] protected IJSRuntime JSRuntime { get; set; } = null!;

        protected CardCollectionDetailModel? Collection { get; set; }
        protected ICollection<CardCollectionListModel> UserCollections { get; set; } = new List<CardCollectionListModel>();
        protected CardCreateModel NewCard { get; set; } = new()
        {
            QuestionType = CardQuestionType.Text,
            QuestionText = string.Empty,
            QuestionImageUrl = string.Empty,
            AnswerType = CardAnswerType.Text,
            CorrectAnswerText = string.Empty,
            Description = string.Empty,
            CardCollectionId = Guid.Empty
        };

        protected string? ErrorMessage { get; set; }
        protected bool IsSubmitting { get; set; } = false;
        protected bool IsDeleting { get; set; } = false;
        protected Guid DeletingCardId { get; set; } = Guid.Empty;
        protected bool IsUnauthorized { get; set; } = false;
        protected bool IsLoading { get; set; } = true;
        protected Guid CurrentUserId { get; set; } = Guid.Empty;
        protected bool IsAdmin { get; set; } = false;

        // For change collection modal
        protected bool ShowChangeCollectionModal { get; set; } = false;
        protected Guid SelectedCardForMove { get; set; } = Guid.Empty;
        protected Guid SelectedTargetCollection { get; set; } = Guid.Empty;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Get current user ID and role
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var userIdClaim = authState.User.FindFirst(ClaimTypes.NameIdentifier) 
                    ?? authState.User.FindFirst("sub");
                
                if (userIdClaim?.Value != null && Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    CurrentUserId = userId;
                }

                IsAdmin = authState.User.IsInRole("admin");

                Collection = await CardCollectionFacade.GetByIdAsync(CollectionId);

                if (Collection is null)
                {
                    NavigationManager.NavigateTo("/collections");
                    return;
                }

                // Check authorization - only creator or admin can manage cards
                if (Collection.CreatorId != CurrentUserId && !IsAdmin)
                {
                    IsUnauthorized = true;
                    IsLoading = false;
                    return;
                }

                // Load user's collections for move card functionality
                await LoadUserCollectionsAsync();

                IsLoading = false;
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load collection: {ex.Message}";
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

        protected void GoBack() => NavigationManager.NavigateTo($"/collections/{CollectionId}");

        protected async Task AddCard()
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(NewCard.CorrectAnswerText))
                {
                    ErrorMessage = "Answer is required.";
                    return;
                }

                if (NewCard.QuestionType == CardQuestionType.Text && string.IsNullOrWhiteSpace(NewCard.QuestionText))
                {
                    ErrorMessage = "Question text is required.";
                    return;
                }

                if (NewCard.QuestionType == CardQuestionType.Image && string.IsNullOrWhiteSpace(NewCard.QuestionImageUrl))
                {
                    ErrorMessage = "Image URL is required.";
                    return;
                }

                IsSubmitting = true;
                ErrorMessage = null;

                // Set collection ID
                NewCard = NewCard with { CardCollectionId = CollectionId };

                // Create card via API
                await CardFacade.CreateAsync(NewCard);

                // Reload collection to get updated cards
                Collection = await CardCollectionFacade.GetByIdAsync(CollectionId);

                // Reset form
                NewCard = new()
                {
                    QuestionType = CardQuestionType.Text,
                    QuestionText = string.Empty,
                    QuestionImageUrl = string.Empty,
                    AnswerType = CardAnswerType.Text,
                    CorrectAnswerText = string.Empty,
                    Description = string.Empty,
                    CardCollectionId = Guid.Empty
                };

                StateHasChanged();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                ErrorMessage = "Only the creator of the collection or admin can add cards.";
                IsSubmitting = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to add card: {ex.Message}";
                IsSubmitting = false;
            }
            finally
            {
                if (IsSubmitting)
                {
                    IsSubmitting = false;
                }
            }
        }

        protected async Task DeleteCard(Guid cardId)
        {
            try
            {
                if (!await ConfirmDelete())
                    return;

                IsDeleting = true;
                DeletingCardId = cardId;
                ErrorMessage = null;

                // Delete via API
                await CardFacade.DeleteAsync(cardId);

                // Reload collection
                Collection = await CardCollectionFacade.GetByIdAsync(CollectionId);

                // Reset deletion state
                IsDeleting = false;
                DeletingCardId = Guid.Empty;

                StateHasChanged();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                ErrorMessage = "Only the creator of the collection or admin can delete cards.";
                IsDeleting = false;
                DeletingCardId = Guid.Empty;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to delete card: {ex.Message}";
                IsDeleting = false;
                DeletingCardId = Guid.Empty;
                StateHasChanged();
            }
        }

        protected void OpenChangeCollectionModal(Guid cardId)
        {
            SelectedCardForMove = cardId;
            SelectedTargetCollection = Guid.Empty;
            ShowChangeCollectionModal = true;
        }

        protected void CloseChangeCollectionModal()
        {
            ShowChangeCollectionModal = false;
            SelectedCardForMove = Guid.Empty;
            SelectedTargetCollection = Guid.Empty;
        }

        protected async Task MoveCardToCollection()
        {
            try
            {
                if (SelectedTargetCollection == Guid.Empty)
                {
                    ErrorMessage = "Please select a target collection.";
                    return;
                }

                if (SelectedTargetCollection == CollectionId)
                {
                    ErrorMessage = "Card is already in this collection.";
                    return;
                }

                IsSubmitting = true;
                ErrorMessage = null;

                // Move card via API
                await CardCollectionFacade.AddCardToCollectionAsync(SelectedCardForMove, SelectedTargetCollection);

                // Reload collection
                Collection = await CardCollectionFacade.GetByIdAsync(CollectionId);

                CloseChangeCollectionModal();
                StateHasChanged();
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                ErrorMessage = "Only the creator of both collections or admin can move cards.";
                IsSubmitting = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to move card: {ex.Message}";
                IsSubmitting = false;
            }
            finally
            {
                if (IsSubmitting)
                {
                    IsSubmitting = false;
                }
            }
        }

        protected void EditCard(Guid cardId)
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}/cards/{cardId}/edit");
        }

        protected void ViewCard(Guid cardId)
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}/cards/{cardId}");
        }

        private async Task<bool> ConfirmDelete()
        {
            return await JSRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to delete this card?");
        }
    }
}
