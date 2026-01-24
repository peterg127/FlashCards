using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.Models.Lecture;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class LectureEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var lectureEndpoints = endpointRouteBuilder.MapGroup("/lectures")
            .WithTags("Lecture");

        lectureEndpoints.MapPost(
                "/start/{cardCollectionId:guid}",
                async Task<Results<Ok<LectureDetailModel>, BadRequest<string>>> (
                    [FromServices] ILectureFacade lectureFacade,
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

                        var result = await lectureFacade.StartLecture(cardCollectionId, userId.Value);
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

        lectureEndpoints.MapPost(
                "/{lectureId:guid}/end",
                async Task<Results<Ok<LectureDetailModel>, BadRequest<string>, NotFound, ForbidHttpResult>> (
                    [FromServices] ILectureFacade lectureFacade,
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

                        var result = await lectureFacade.EndLecture(lectureId, userId.Value, userRoles);
                        return TypedResults.Ok(result);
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
            .WithName("EndLecture")
            .WithOpenApi();

        lectureEndpoints.MapGet(
                "/{lectureId:guid}",
                async Task<Results<Ok<LectureDetailModel>, BadRequest<string>, NotFound>> (
                    [FromServices] ILectureFacade lectureFacade,
                    Guid lectureId) =>
                {
                    try
                    {
                        var result = await lectureFacade.GetLectureById(lectureId);
                        return TypedResults.Ok(result);
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                    catch (KeyNotFoundException)
                    {
                        return TypedResults.NotFound();
                    }
                })
            .WithName("GetLectureById")
            .WithOpenApi();

        lectureEndpoints.MapDelete(
                "/{lectureId:guid}",
                async Task<Results<NoContent, BadRequest<string>, NotFound, ForbidHttpResult>> (
                    [FromServices] ILectureFacade lectureFacade,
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

                        var success = await lectureFacade.DeleteLectureAsync(lectureId, userId.Value, userRoles);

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
            .WithName("DeleteLecture")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}