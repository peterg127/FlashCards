using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class CardResultEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var cardResultEndpoints = endpointRouteBuilder.MapGroup("/cardresults")
            .WithTags("CardResult");

        cardResultEndpoints.MapPost(
                "/",
                async Task<Results<Ok<CardResultDetailModel>, BadRequest<string>, Conflict<string>>> (
                    [FromServices] ICardResultFacade cardResultFacade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    [FromBody] CardResultCreateModel model) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var created = await cardResultFacade.CreateAsync(model.CardId, model.LectureId, userId.Value);
                        return TypedResults.Ok(created);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                    catch (InvalidOperationException ex)
                    {
                        return TypedResults.Conflict(ex.Message);
                    }
                })
                .RequireAuthorization()
                .AddEndpointFilter<ValidationFilter<CardResultCreateModel>>()
                .WithName("CreateCardResult")
                .WithOpenApi();

        cardResultEndpoints.MapPut(
                "/set",
                async Task<Results<Ok<bool>, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>> (
                    [FromServices] ICardResultFacade cardResultFacade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    Guid cardResultId,
                    bool isCorrect) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        var userRoles = GetUserRoles(httpContextAccessor);

                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var result = await cardResultFacade.SetCardResultAsync(cardResultId, isCorrect, userId.Value, userRoles);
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
                        return TypedResults.Problem("An unexpected error occurred while setting the card result.");
                    }
                })
            .RequireAuthorization()
            .WithName("SetCardResult")
            .WithOpenApi();

        cardResultEndpoints.MapDelete(
                "/{id:guid}",
                async Task<Results<NoContent, NotFound, BadRequest<string>, ForbidHttpResult, ProblemHttpResult>> (
                    [FromServices] ICardResultFacade cardResultFacade,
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

                        var success = await cardResultFacade.DeleteAsync(id, userId.Value, userRoles);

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
                        return TypedResults.Problem("An unexpected error occurred while deleting the card result.");
                    }
                })
            .RequireAuthorization()
            .WithName("DeleteCardResult")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}