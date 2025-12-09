using FlashCards.Api.BL.Facades.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class LectureEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var lectureEndpoints = endpointRouteBuilder.MapGroup("/Lectures")
            .WithTags("Lecture");

        lectureEndpoints.MapPost("/start/{cardCollectionId:guid}", async (
                [FromServices] ILectureFacade facade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                Guid cardCollectionId) =>
                {
                    try
                    {
                        var userIdString = GetUserId(httpContextAccessor);

                        if (string.IsNullOrWhiteSpace(userIdString) || !Guid.TryParse(userIdString, out var userId))
                            return Results.BadRequest("Invalid or missing user ID.");

                        var result = await facade.StartLecture(cardCollectionId, userId);
                        return TypedResults.Ok(result);
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.BadRequest(ex.Message);
                    }
                })
            .WithName("StartLecture")
            .WithOpenApi();

        lectureEndpoints.MapPut("/end/{lectureId:guid}", async ([FromServices] ILectureFacade facade, Guid lectureId) =>
            {
                try
                {
                    var result = await facade.EndLecture(lectureId);
                    return TypedResults.Ok(result);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
                catch (KeyNotFoundException ex)
                {
                    return Results.NotFound(ex.Message);
                }
            })
            .WithName("EndLecture")
            .WithOpenApi();


        return endpointRouteBuilder;
    }
}