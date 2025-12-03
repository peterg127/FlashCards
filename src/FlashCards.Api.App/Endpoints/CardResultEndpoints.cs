using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class CardResultEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var cardResultEndpoints = endpointRouteBuilder.MapGroup("/cardresults")
            .WithTags("CardResult");

        cardResultEndpoints.MapPost("/", async ([FromServices] ICardResultFacade cardResultFacade, CardResultCreateModel model) =>
        {
            if (model.CardId == Guid.Empty || model.UserId == Guid.Empty || model.LectureId == Guid.Empty)
                return Results.BadRequest("CardId, UserId, and LectureId must be provided.");

            var success = await cardResultFacade.SetCardResultAsync(model.CardId, model.UserId, model.LectureId, model.IsCorrect);
            return success ? TypedResults.Ok(model.IsCorrect) : Results.BadRequest("Failed to mark card result as correct.");
        }).WithName("MarkCardResultAsCorrect").WithOpenApi();

        cardResultEndpoints.MapDelete("/{id:guid}", async ([FromServices] ICardResultFacade cardResultFacade, Guid id) =>
        {
            var success = await cardResultFacade.DeleteAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        }).WithName("DeleteCardResult").WithOpenApi();

        return endpointRouteBuilder;
    }
}