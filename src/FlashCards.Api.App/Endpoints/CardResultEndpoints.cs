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

        cardResultEndpoints.MapPost("/", async (
                [FromServices] ICardResultFacade cardResultFacade,
                [FromBody] CardResultCreateModel model) =>
            {
                try
                {
                    var created = await cardResultFacade.CreateAsync(model.CardId, model.UserId, model.LectureId);
                    return TypedResults.Ok(created);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Conflict(ex.Message); 
                }
            })
            .WithName("CreateCardResult")
            .WithOpenApi();

        cardResultEndpoints.MapPost("/set", async (
                [FromServices] ICardResultFacade cardResultFacade,
                Guid cardResultId,
                bool isCorrect) =>
            {
                try
                {
                    var result = await cardResultFacade.SetCardResultAsync(cardResultId, isCorrect);
                    return TypedResults.Ok(result);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            })
            .WithName("SetCardResult")
            .WithOpenApi();

        cardResultEndpoints.MapDelete("/{id:guid}", async ([FromServices] ICardResultFacade cardResultFacade, Guid id) =>
        {
            var success = await cardResultFacade.DeleteAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        }).WithName("DeleteCardResult").WithOpenApi();

        return endpointRouteBuilder;
    }
}