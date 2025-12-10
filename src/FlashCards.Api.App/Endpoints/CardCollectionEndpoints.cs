using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlashCards.Api.App.Endpoints;

public class CardCollectionEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var cardCollectionEndpoints = endpointRouteBuilder.MapGroup("/cardcollections")
            .WithTags("CardCollection");

        cardCollectionEndpoints.MapGet("/", async ([FromServices] ICardCollectionFacade facade,
                                       [FromQuery] int page = 1,
                                       [FromQuery] int pageSize = 10,
                                       [FromQuery] bool ascending = true,
                                       [FromQuery] string[]? sortFields = null,
                                       [FromQuery] bool filterAvailableCollections = false,
                                       [FromQuery] DateTime? cardsStartTime = null,
                                       [FromQuery] DateTime? cardsEndTime = null) =>
        {
            var filter = new CardCollectionFilter
            {
                Page = page,
                PageSize = pageSize,
                Ascending = ascending,
                SortFields = sortFields?.ToList(),
                FilterAvailableCollections = filterAvailableCollections,
                CardsStartTime = cardsStartTime,
                CardsEndTime = cardsEndTime
            };
            var items = await facade.GetAllAsync(filter, Guid.Empty);
            return TypedResults.Ok(items);
        }).WithName("GetAllCardCollections").WithOpenApi();

        cardCollectionEndpoints.MapGet("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id) =>
        {
            var result = await facade.GetByIdAsync(id);
            return result != null ? TypedResults.Ok(result) : Results.NotFound();
        }).RequireAuthorization().WithName("GetCardCollectionById").WithOpenApi();

        cardCollectionEndpoints.MapPost("/", async (
            [FromServices] ICardCollectionFacade facade,
            [FromServices] IHttpContextAccessor httpContextAccessor,
            CardCollectionCreateModel model) =>
        {
            try
            {
                var userId = GetUserId(httpContextAccessor);
                if (userId is null)
                    return Results.BadRequest("Invalid or missing user ID.");
                
                var result = await facade.CreateAsync(model, userId.Value);
                return Results.Created($"/api/cardcollections/{result.Id}", result);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        }).WithName("CreateCardCollection").WithOpenApi();

        cardCollectionEndpoints.MapPut("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id, CardCollectionUpdateModel model) =>
        {
            if (id != model.Id) return Results.BadRequest("ID in URL does not match model ID.");
            var result = await facade.UpdateAsync(model);
            return result != null ? TypedResults.Ok(result) : Results.NotFound();
        }).RequireAuthorization()
        .WithName("UpdateCardCollection").WithOpenApi();

        cardCollectionEndpoints.MapPut("/addcardtocollection/", async (
            Guid cardId,
            Guid collectionId,
            [FromServices] ICardCollectionFacade facade,
            [FromServices] IHttpContextAccessor httpContextAccessor) =>
        {
            var userId = GetUserId(httpContextAccessor);
            if (userId is null)
                return Results.BadRequest("Invalid or missing user ID.");


            var updated = await facade.AddCardToCardCollection(cardId, collectionId, userId.Value);
            return updated != null ? TypedResults.Ok(updated) : Results.BadRequest("Failed to add card to collection.");

        }).RequireAuthorization()
        .WithName("AddCardToCollection").WithOpenApi();

        // DELETE endpoint with authorization: Admin can delete any, User can only delete their own
        cardCollectionEndpoints.MapDelete("/{id:guid}", async (
            Guid id,
            [FromServices] ICardCollectionFacade facade,
            HttpContext httpContext) =>
        {
            // Check if user is authenticated
            if (!httpContext.User.Identity?.IsAuthenticated ?? true)
                return Results.Unauthorized();

            // Get user's subject ID and roles
            var subject = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? httpContext.User.FindFirst("sub")?.Value;
            var isAdmin = httpContext.User.FindAll(ClaimTypes.Role)
                .Any(c => c.Value.Equals(UserRoles.Admin, StringComparison.OrdinalIgnoreCase));

            // Get the collection
            var collection = await facade.GetByIdAsync(id);
            if (collection == null)
                return Results.NotFound();

            // Authorization: Admin can delete any, User can only delete their own
            if (!isAdmin && collection.CreatorId.ToString() != subject)
                return Results.Forbid();

            var success = await facade.DeleteAsync(id);
            return success ? Results.NoContent() : Results.NotFound();

        }).RequireAuthorization()
        .WithName("DeleteCardCollection").WithOpenApi();

        cardCollectionEndpoints.MapGet("/search", async ([FromServices] ICardCollectionFacade facade,
                                              [FromQuery] string? titlePart,
                                              [FromQuery] string? creatorNamePart) =>
        {
            if (string.IsNullOrWhiteSpace(titlePart) && string.IsNullOrWhiteSpace(creatorNamePart))
                return Results.BadRequest("At least one search parameter must be provided.");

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

            // Remove duplicates if both searches overlap
            var distinctResults = results.GroupBy(c => c.Id).Select(g => g.First()).ToList();

            return TypedResults.Ok(distinctResults);
        }).WithName("SearchCardCollections").WithOpenApi();

        return endpointRouteBuilder;
    }
}