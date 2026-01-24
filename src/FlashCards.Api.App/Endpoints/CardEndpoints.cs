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
                async Task<Ok<List<CardListModel>>> (
                    [FromServices] ICardFacade cardFacade,
                    [FromQuery] int page = 1,
                    [FromQuery] int pageSize = 10) =>
                {
                    var filter = new CardFilter
                    {
                        WithCardCollections = false,
                        WithCardResult = false,
                        Page = page,
                        PageSize = pageSize
                    };

                    var items = await cardFacade.GetAllAsync(filter);
                    return TypedResults.Ok(items);
                })
            .WithName("GetAllCards")
            .WithOpenApi();

        cardEndpoints.MapGet(
                "/{id:guid}",
                async Task<Results<Ok<CardDetailModel>, NotFound>> (
                    [FromServices] ICardFacade cardFacade,
                    Guid id) =>
                {
                    var result = await cardFacade.GetByIdAsync(id);
                    return result is not null
                        ? TypedResults.Ok(result)
                        : TypedResults.NotFound();
                })
            .WithName("GetCardById")
            .WithOpenApi();

        cardEndpoints.MapPost(
                "/",
                async Task<Results<Ok<CardDetailModel>, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>>(
                    [FromServices] ICardFacade cardFacade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    CardCreateModel model) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        var userRoles = GetUserRoles(httpContextAccessor);

                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var result = await cardFacade.CreateAsync(model, userId.Value, userRoles);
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
                        return TypedResults.Problem("An unexpected error occurred while creating the card.");
                    }
                })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<CardCreateModel>>()
            .WithName("CreateCard")
            .WithOpenApi();

        cardEndpoints.MapPut(
                "/{id:guid}",
                async Task<Results<Ok<CardDetailModel>, NotFound, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>>(
                    [FromServices] ICardFacade cardFacade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    Guid id,
                    CardUpdateModel model) =>
                {
                    try
                    {
                        if (id != model.Id)
                        {
                            return TypedResults.BadRequest("ID in URL does not match model ID.");
                        }

                        var userId = GetUserId(httpContextAccessor);
                        var userRoles = GetUserRoles(httpContextAccessor);

                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var result = await cardFacade.UpdateAsync(model, userId.Value, userRoles);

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
                        return TypedResults.Problem("An unexpected error occurred while updating the card.");
                    }
                })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<CardUpdateModel>>()
            .WithName("UpdateCard")
            .WithOpenApi();

        cardEndpoints.MapDelete(
                "/{id:guid}",
                async Task<Results<NoContent, NotFound, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>>(
                    [FromServices] ICardFacade cardFacade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    Guid id) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        var userRoles = GetUserRoles(httpContextAccessor);

                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var success = await cardFacade.DeleteAsync(id, userId.Value, userRoles);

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
                        return TypedResults.Problem("An unexpected error occurred while deleting the card.");
                    }
                })
            .RequireAuthorization()
            .WithName("DeleteCard")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}