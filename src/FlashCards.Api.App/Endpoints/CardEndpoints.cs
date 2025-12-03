using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class CardEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var cardEndpoints = endpointRouteBuilder.MapGroup("/cards")
            .WithTags("Card");

        cardEndpoints.MapGet("/", async ([FromServices] ICardFacade cardFacade, [FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        {
            var filter = new CardFilter { WithCardCollections = false, WithCardResult = false };
            var items = await cardFacade.GetAllAsync(filter);
            return TypedResults.Ok(items);
        }).WithName("GetAllCards").WithOpenApi();

        cardEndpoints.MapGet("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id) =>
        {
            var result = await cardFacade.GetByIdAsync(id);
            return result != null ? TypedResults.Ok(result) : Results.NotFound();
        }).WithName("GetCardById").WithOpenApi();

        cardEndpoints.MapPost("/", async ([FromServices] ICardFacade cardFacade, CardCreateModel model) =>
        {
            var result = await cardFacade.CreateAsync(model);
            return Results.Created($"/api/cards/{result.Id}", result);
        }).WithName("CreateCard").WithOpenApi();

        cardEndpoints.MapPut("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id, CardUpdateModel model) =>
        {
            if (id != model.Id) return Results.BadRequest("ID in URL does not match model ID.");
            var result = await cardFacade.UpdateAsync(model);
            return result != null ? TypedResults.Ok(result) : Results.NotFound();
        }).WithName("UpdateCard").WithOpenApi();

        cardEndpoints.MapDelete("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id) =>
        {
            var success = await cardFacade.DeleteAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        }).WithName("DeleteCard").WithOpenApi();

        return endpointRouteBuilder;
    }
}