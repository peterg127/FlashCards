using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.Models.Lecture;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class LectureEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var lectureEndpoints = endpointRouteBuilder.MapGroup("/Lectures")
            .WithTags("Lecture");

        lectureEndpoints.MapPost(
                "/start/{cardCollectionId:guid}",
                async Task<Results<Ok<LectureDetailModel>, BadRequest<string>>> (
                    [FromServices] ILectureFacade facade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    Guid cardCollectionId) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var result = await facade.StartLecture(cardCollectionId, userId.Value);
                        return TypedResults.Ok(result);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                })
            .RequireAuthorization()
            .WithName("StartLecture")
            .WithOpenApi();

        lectureEndpoints.MapGet(
                "/{lectureId:guid}",
                async Task<Results<Ok<LectureDetailModel>, BadRequest<string>, NotFound<string>, ForbidHttpResult, ProblemHttpResult>> (
                    [FromServices] ILectureFacade facade,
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

                        var result = await facade.GetLectureById(lectureId);

                        return TypedResults.Ok(result);
                    }
                    catch (KeyNotFoundException ex)
                    {
                        return TypedResults.NotFound(ex.Message);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        return TypedResults.Forbid();
                    }
                    catch (Exception)
                    {
                        return TypedResults.Problem("An unexpected error occurred while retrieving the lecture.");
                    }
                })
            .RequireAuthorization()
            .WithName("GetLecture")
            .WithOpenApi();

        lectureEndpoints.MapPut(
                "/end/{lectureId:guid}",
                async Task<Results<Ok<LectureDetailModel>, BadRequest<string>, NotFound<string>, ForbidHttpResult, ProblemHttpResult>> (
                    [FromServices] ILectureFacade facade,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    Guid lectureId) =>
                {
                    try
                    {
                        var userId = GetUserId(httpContextAccessor);
                        var userRoles = GetUserRoles(httpContextAccessor);

                        if (userId is null)
                        {
                            return TypedResults.BadRequest("Invalid or missing user ID.");
                        }

                        var result = await facade.EndLecture(lectureId, userId.Value, userRoles);

                        return TypedResults.Ok(result);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                    catch (KeyNotFoundException ex)
                    {
                        return TypedResults.NotFound(ex.Message);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        return TypedResults.Forbid();
                    }
                    catch (Exception)
                    {
                        return TypedResults.Problem("An unexpected error occurred while ending the lecture.");
                    }
                })
            .RequireAuthorization()
            .WithName("EndLecture")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}