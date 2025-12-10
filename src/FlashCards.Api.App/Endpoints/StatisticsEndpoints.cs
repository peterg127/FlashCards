using FlashCards.Api.BL.Facades.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class StatisticsEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var statisticsEndpoints = endpointRouteBuilder.MapGroup("/statistics")
            .WithTags("Statistics");

        statisticsEndpoints.MapGet("/", async (
            [FromServices] IStatisticsFacade facade,
            [FromServices] IHttpContextAccessor httpContextAccessor) =>
            {
                try
                {
                    var userId = GetUserId(httpContextAccessor);
                    if (userId is null)
                        return Results.BadRequest("Invalid or missing user ID.");

                    var stats = await facade.GetUserStatisticsAsync(userId.Value);
                    return TypedResults.Ok(stats);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            })
            .WithName("GetUserStatistics")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}