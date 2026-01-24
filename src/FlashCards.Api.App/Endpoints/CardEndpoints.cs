using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class CardEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var cardEndpoints = endpointRouteBuilder.MapGroup("/cards")
            .WithTags("Card");

        cardEndpoints.MapGet(
                "/",
                async Task<Ok<List<CardListModel>>>(
                    [FromServices] ICardFacade facade,
                    [FromQuery] int page = 1,
                    [FromQuery] int pageSize = 10,
                    [FromQuery] bool ascending = true,
                    [FromQuery] string[]? sortFields = null,
                    [FromQuery] string? questionTitle = null,
                    [FromQuery] string? description = null,
                    [FromQuery] Guid? cardCollectionId = null) =>
                {
                    var filter = new CardFilter
                    {
                        Page = page,
                        PageSize = pageSize,
                        Ascending = ascending,
                        SortFields = sortFields?.ToList(),
                        QuestionTitle = questionTitle,
                        Description = description,
                        CardCollectionId = cardCollectionId,
                        WithCardCollections = true
                    };

                    var items = await facade.GetAllAsync(filter);
                    return TypedResults.Ok(items);
                })
            .WithName("GetAllCards")
            .WithOpenApi();

        cardEndpoints.MapGet(
                "/{id:guid}",
                async Task<Results<Ok<CardDetailModel>, NotFound>>(
                    [FromServices] ICardFacade facade,
                    Guid id) =>
                {
                    var result = await facade.GetByIdAsync(id);
                    return result != null
                        ? TypedResults.Ok(result)
                        : TypedResults.NotFound();
                })
            .WithName("GetCardById")
            .WithOpenApi();

        cardEndpoints.MapPost(
                "/",
                async Task<Results<Ok<CardDetailModel>, BadRequest<string>>>(
                    [FromServices] ICardFacade facade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    CardCreateModel model) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var userRoles = GetUserRoles(httpContextAccessor);
                        var result = await facade.CreateAsync(model, userId.Value, userRoles);
                        return TypedResults.Ok(result);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<CardCreateModel>>()
            .WithName("CreateCard")
            .WithOpenApi();

        cardEndpoints.MapPut(
                "/",
                async Task<Results<Ok<CardDetailModel>, NotFound, BadRequest<string>, ForbidHttpResult>>(
                    [FromServices] ICardFacade facade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    CardUpdateModel model) =>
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
                })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<CardUpdateModel>>()
            .WithName("UpdateCard")
            .WithOpenApi();

        cardEndpoints.MapDelete(
                "/{id:guid}",
                async Task<Results<NoContent, NotFound, BadRequest<string>, ForbidHttpResult>>(
                    Guid id,
                    [FromServices] ICardFacade facade,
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
                })
            .RequireAuthorization()
            .WithName("DeleteCard")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}