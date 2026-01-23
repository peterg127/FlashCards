using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class CardCollectionEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var cardCollectionEndpoints = endpointRouteBuilder.MapGroup("/cardcollections")
            .WithTags("CardCollection");

        cardCollectionEndpoints.MapGet(
            "/",
            async Task<Ok<List<CardCollectionListModel>>>(
                [FromServices] ICardCollectionFacade facade,
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] bool? ascending = null,
                [FromQuery] string[]? sortFields = null,
                [FromQuery] bool filterAvailableCollections = false,
                [FromQuery] DateTime? cardsStartTime = null,
                [FromQuery] DateTime? cardsEndTime = null) =>
            {
                var filter = new CardCollectionFilter
                {
                    Page = page,
                    PageSize = pageSize,
                    Ascending = ascending ?? true,
                    SortFields = sortFields?.ToList(),
                    FilterAvailableCollections = filterAvailableCollections,
                    CardsStartTime = cardsStartTime,
                    CardsEndTime = cardsEndTime
                };

                var items = await facade.GetAllAsync(filter, Guid.Empty).ConfigureAwait(false);
                return TypedResults.Ok(items);
            })
            .WithName("GetAllCardCollections")
            .WithOpenApi();

        cardCollectionEndpoints.MapGet(
            "/{id:guid}",
            async Task<Results<Ok<CardCollectionDetailModel>, NotFound, UnauthorizedHttpResult>>(
                [FromServices] ICardCollectionFacade facade,
                Guid id) =>
            {
                var result = await facade.GetByIdAsync(id);
                return result != null
                    ? TypedResults.Ok(result)
                    : TypedResults.NotFound();
            })
            .RequireAuthorization()
            .WithName("GetCardCollectionById")
            .WithOpenApi();

        cardCollectionEndpoints.MapPost(
            "/",
            async Task<Results<Ok<CardCollectionDetailModel>, BadRequest<string>>>(
                [FromServices] ICardCollectionFacade facade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                CardCollectionCreateModel model) =>
            {
                try
                {
                    var userId = GetUserId(httpContextAccessor);
                    if (userId is null)
                    {
                        return TypedResults.BadRequest("Invalid or missing user ID.");
                    }

                    var result = await facade.CreateAsync(model, userId.Value);
                    return TypedResults.Ok(result);
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
            })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<CardCollectionCreateModel>>()
            .WithName("CreateCardCollection")
            .WithOpenApi();

        cardCollectionEndpoints.MapPut(
            "/",
            async Task<Results<Ok<CardCollectionDetailModel>, NotFound, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>>(
                [FromServices] ICardCollectionFacade facade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                CardCollectionUpdateModel model) =>
            {
                try
                {
                    var userId = GetUserId(httpContextAccessor);
                    var userRoles = GetUserRoles(httpContextAccessor);

                    if (userId is null)
                    {
                        return TypedResults.BadRequest("Invalid or missing user ID.");
                    }

                    var result = await facade.UpdateAsync(model, userId.Value, userRoles);

                    if (result is null)
                    {
                        return TypedResults.NotFound();
                    }

                    return TypedResults.Ok(result);
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
                catch (UnauthorizedAccessException)
                {
                    return TypedResults.Forbid();
                }
                catch (Exception)
                {
                    return TypedResults.Problem("An unexpected error occurred while updating the card collection.");
                }
            })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<CardCollectionUpdateModel>>()
            .WithName("UpdateCardCollection")
            .WithOpenApi();

        cardCollectionEndpoints.MapPut(
            "/addcardtocollection/",
            async Task<Results<Ok<CardCollectionDetailModel>, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>>(
                Guid cardId,
                Guid collectionId,
                [FromServices] ICardCollectionFacade facade,
                [FromServices] IHttpContextAccessor httpContextAccessor) =>
            {
                try
                {
                    var userId = GetUserId(httpContextAccessor);
                    var userRoles = GetUserRoles(httpContextAccessor);

                    if (userId is null)
                    {
                        return TypedResults.BadRequest("Invalid or missing user ID.");
                    }

                    var updated = await facade.AddCardToCardCollection(cardId, collectionId, userId.Value, userRoles);

                    return updated is null
                        ? TypedResults.BadRequest("Failed to add card to collection.")
                        : TypedResults.Ok(updated);
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    return TypedResults.Forbid();
                }
                catch (Exception)
                {
                    return TypedResults.Problem("An unexpected error occurred while adding the card to the collection.");
                }
            })
            .RequireAuthorization()
            .WithName("AddCardToCollection")
            .WithOpenApi();

        cardCollectionEndpoints.MapDelete(
            "/{id:guid}",
            async Task<Results<NoContent, NotFound, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>>(
                Guid id,
                [FromServices] ICardCollectionFacade facade,
                [FromServices] IHttpContextAccessor httpContextAccessor) =>
            {
                try
                {
                    var userId = GetUserId(httpContextAccessor);
                    var userRoles = GetUserRoles(httpContextAccessor);

                    if (userId is null)
                    {
                        return TypedResults.BadRequest("Invalid or missing user ID.");
                    }

                    var success = await facade.DeleteAsync(id, userId.Value, userRoles);

                    return success
                        ? TypedResults.NoContent()
                        : TypedResults.NotFound();
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
                catch (UnauthorizedAccessException)
                {
                    return TypedResults.Forbid();
                }
                catch (Exception)
                {
                    return TypedResults.Problem("An unexpected error occurred while deleting the card collection.");
                }
            })
            .RequireAuthorization()
            .WithName("DeleteCardCollection")
            .WithOpenApi();

        cardCollectionEndpoints.MapGet(
            "/search",
            async Task<Results<Ok<List<CardCollectionListModel>>, BadRequest<string>>>(
                [FromServices] ICardCollectionFacade facade,
                [FromQuery] string? titlePart,
                [FromQuery] string? creatorNamePart) =>
            {
                if (string.IsNullOrWhiteSpace(titlePart) && string.IsNullOrWhiteSpace(creatorNamePart))
                {
                    return TypedResults.BadRequest("At least one search parameter must be provided.");
                }

                var results = new List<CardCollectionListModel>();

                if (!string.IsNullOrWhiteSpace(titlePart))
                {
                    var byTitle = await facade.FindByTitleAsync(titlePart);
                    results.AddRange(byTitle);
                }

                if (!string.IsNullOrWhiteSpace(creatorNamePart))
                {
                    var byCreator = await facade.FindByCreatorNameAsync(creatorNamePart);
                    results.AddRange(byCreator);
                }

                var distinctResults = results
                    .GroupBy(c => c.Id)
                    .Select(g => g.First())
                    .ToList();

                return TypedResults.Ok(distinctResults);
            })
            .WithName("SearchCardCollections")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}