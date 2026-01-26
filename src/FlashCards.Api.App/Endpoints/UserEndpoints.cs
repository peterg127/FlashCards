using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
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
            async Task<Ok<List<UserListModel>>>(
                [FromServices] IUserFacade userFacade,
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
                var items = await userFacade.GetAllAsync(filter);
                return TypedResults.Ok(items);
            })
            .WithName("GetAllUsers")
            .WithOpenApi();

        userEndpoints.MapGet(
            "/{id:guid}",
            async Task<Results<Ok<UserDetailModel>, NotFound>>(
                [FromServices] IUserFacade userFacade,
                Guid id) =>
            {
                var result = await userFacade.GetByIdAsync(id, Guid.Empty);
                return result != null
                    ? TypedResults.Ok(result)
                    : TypedResults.NotFound();
            })
            .WithName("GetUserById")
            .WithOpenApi();

        userEndpoints.MapPost(
            "/",
            async Task<Results<Ok<UserDetailModel>, BadRequest<string>>>(
                [FromServices] IUserFacade userFacade,
                UserCreateModel model) =>
            {
                try
                {
                    var result = await userFacade.CreateAsync(model, Guid.Empty);
                    return TypedResults.Ok(result);
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
            })
            .AddEndpointFilter<ValidationFilter<UserCreateModel>>()
            .WithName("CreateUser")
            .WithOpenApi();

        userEndpoints.MapPut(
            "/{id:guid}",
            async Task<Results<Ok<UserDetailModel>, BadRequest<string>, NotFound>>(
                [FromServices] IUserFacade userFacade,
                Guid id,
                UserUpdateModel model) =>
            {
                try
                {
                    if (id != model.Id)
                    {
                        return TypedResults.BadRequest("ID in URL does not match model ID.");
                    }

                    var result = await userFacade.UpdateAsync(model, Guid.Empty);
                    return result != null
                        ? TypedResults.Ok(result)
                        : TypedResults.NotFound();
                }
                catch (ArgumentException ex)
                {
                    return TypedResults.BadRequest(ex.Message);
                }
            })
            .AddEndpointFilter<ValidationFilter<UserUpdateModel>>()
            .WithName("UpdateUser")
            .WithOpenApi();

        userEndpoints.MapDelete(
            "/{id:guid}",
            async Task<Results<NoContent, NotFound, BadRequest<string>>>(
                [FromServices] IUserFacade userFacade,
                Guid id) =>
            {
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
            .WithName("SearchUsers")
            .WithOpenApi();

        return endpointRouteBuilder;
    }
}