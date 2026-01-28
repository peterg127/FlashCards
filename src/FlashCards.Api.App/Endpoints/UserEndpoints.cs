using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class UserEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var userEndpoints = endpointRouteBuilder.MapGroup("/users")
            .WithTags("User");

        userEndpoints.MapGet(
            "/",
            async Task<Results<Ok<List<UserListModel>>, BadRequest<string>, ForbidHttpResult>> (
                [FromServices] IUserFacade userFacade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] bool ascending = true,
                [FromQuery] string? roleEquals = null,
                [FromQuery] string[]? sortFields = null) =>
            {
                var filter = new UserFilter
                {
                    Page = page,
                    PageSize = pageSize,
                    Ascending = ascending,
                    RoleEquals = roleEquals,
                    SortFields = sortFields?.ToList()
                };
                var userId = GetUserId(httpContextAccessor);
                var isAdmin = IsUserInRole(httpContextAccessor, "admin");
                if (!isAdmin)
                {
                    return TypedResults.Forbid();
                }
                var items = await userFacade.GetAllAsync(filter);
                return TypedResults.Ok(items);
            })
            .RequireAuthorization()
            .WithName("GetAllUsers")
            .WithOpenApi();

        userEndpoints.MapGet(
            "/{id:guid}",
            async Task<Results<Ok<UserDetailModel>, NotFound, ForbidHttpResult>>(
                [FromServices] IUserFacade userFacade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                Guid id) =>
            {
                var userId = GetUserId(httpContextAccessor);
                var userRoles = GetUserRoles(httpContextAccessor);
                var isAdmin = IsUserInRole(httpContextAccessor, "admin");

                // Only admin or the user themselves can view details
                if (userId != id && !isAdmin)
                {
                    return TypedResults.Forbid();
                }

                var result = await userFacade.GetByIdAsync(id, userId ?? Guid.Empty);
                return result != null
                    ? TypedResults.Ok(result)
                    : TypedResults.NotFound();
            })
            .RequireAuthorization()
            .WithName("GetUserById")
            .WithOpenApi();

        userEndpoints.MapPost(
            "/",
            async Task<Results<Ok<UserDetailModel>, BadRequest<string>, ForbidHttpResult>>(
                [FromServices] IUserFacade userFacade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                UserCreateModel model) =>
            {
                var userId = GetUserId(httpContextAccessor);
                var isAdmin = IsUserInRole(httpContextAccessor, "admin");

                // Only admins can create users
                if (!isAdmin)
                {
                    return TypedResults.Forbid();
                }

                try
                {
                    var result = await userFacade.CreateAsync(model, userId ?? Guid.Empty);
                    return TypedResults.Ok(result);
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
            })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<UserCreateModel>>()
            .WithName("CreateUser")
            .WithOpenApi();

        userEndpoints.MapPut(
            "/{id:guid}",
            async Task<Results<Ok<UserDetailModel>, BadRequest<string>, NotFound, ForbidHttpResult>>(
                [FromServices] IUserFacade userFacade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                Guid id,
                UserUpdateModel model) =>
            {
                var userId = GetUserId(httpContextAccessor);
                var isAdmin = IsUserInRole(httpContextAccessor, "admin");

                // Only the user themselves or admins can update
                if (userId != id && !isAdmin)
                {
                    return TypedResults.Forbid();
                }

                try
                {
                    if (id != model.Id)
                    {
                        return TypedResults.BadRequest("ID in URL does not match model ID.");
                    }

                    var result = await userFacade.UpdateAsync(model, userId ?? Guid.Empty);
                    return result != null
                        ? TypedResults.Ok(result)
                        : TypedResults.NotFound();
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
            })
            .RequireAuthorization()
            .AddEndpointFilter<ValidationFilter<UserUpdateModel>>()
            .WithName("UpdateUser")
            .WithOpenApi();

        userEndpoints.MapDelete(
            "/{id:guid}",
            async Task<Results<NoContent, NotFound, BadRequest<string>, ForbidHttpResult>>(
                [FromServices] IUserFacade userFacade,
                [FromServices] IHttpContextAccessor httpContextAccessor,
                Guid id) =>
            {
                var isAdmin = IsUserInRole(httpContextAccessor, "admin");

                // Only admins can delete users
                if (!isAdmin)
                {
                    return TypedResults.Forbid();
                }

                try
                {
                    var success = await userFacade.DeleteAsync(id);
                    return success
                        ? TypedResults.NoContent()
                        : TypedResults.NotFound();
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
            })
            .RequireAuthorization()
            .WithName("DeleteUser")
            .WithOpenApi();

        userEndpoints.MapGet(
            "/search",
            async Task<Results<Ok<List<UserListModel>>, BadRequest<string>>>(
                [FromServices] IUserFacade userFacade,
                [FromQuery] string? namePart) =>
            {
                if (string.IsNullOrWhiteSpace(namePart))
                {
                    return TypedResults.BadRequest("Search parameter 'namePart' is required.");
                }

                var results = await userFacade.SearchByNameAsync(namePart);
                return TypedResults.Ok(results);
            })
            .RequireAuthorization()
            .WithName("SearchUsers")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}