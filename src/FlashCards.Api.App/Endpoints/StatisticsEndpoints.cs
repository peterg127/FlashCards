using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class StatisticsEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var statisticsEndpoints = endpointRouteBuilder.MapGroup("/statistics")
            .WithTags("Statistics");

        statisticsEndpoints.MapGet(
                "/",
                async Task<Results<Ok<StatisticsModel>, BadRequest<string>>> (
                    [FromServices] IStatisticsFacade facade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    [FromQuery] int page = 1,
                    [FromQuery] int pageSize = 10,
                    [FromQuery] bool ascending = true,
                    [FromQuery] string[]? sortFields = null,
                    [FromQuery] bool? isCompleted = null,
                    [FromQuery] DateTimeOffset? startedAtFrom = null,
                    [FromQuery] DateTimeOffset? startedAtTo = null,
                    [FromQuery] string? cardCollectionTitle = null) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var filter = new LectureFilter
                        {
                            Page = page,
                            PageSize = pageSize,
                            Ascending = ascending,
                            SortFields = sortFields?.ToList(),
                            IsCompleted = isCompleted,
                            StartedAtFrom = startedAtFrom,
                            StartedAtTo = startedAtTo,
                            CardCollectionTitle = cardCollectionTitle
                        };

                        var stats = await facade.GetUserStatisticsAsync(userId.Value, filter);
                        return TypedResults.Ok(stats);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                })
            .RequireAuthorization()
            .WithName("GetUserStatistics")
            .WithOpenApi();

        statisticsEndpoints.MapGet(
                "/{lectureId:guid}",
                async Task<Results<Ok<StatisticsDetailModel>, BadRequest<string>, NotFound, ForbidHttpResult>> (
                    [FromServices] IStatisticsFacade facade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    Guid lectureId) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var stats = await facade.GetLectureStatisticsDetailAsync(lectureId, userId.Value);
                        return TypedResults.Ok(stats);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                    catch (KeyNotFoundException)
                    {
                        return TypedResults.NotFound();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        return TypedResults.Forbid();
                    }
                })
            .RequireAuthorization()
            .WithName("GetLectureStatisticsDetail")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}