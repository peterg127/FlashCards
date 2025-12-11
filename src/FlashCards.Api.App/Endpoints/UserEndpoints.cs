using FlashCards.Api.App.Filters;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.Api.App.Endpoints;

public class UserEndpoints : EndpointsBase
{
    public override IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var userEndpoints = endpointRouteBuilder.MapGroup("/users")
            .WithTags("User");

        userEndpoints.MapGet("/", async ([FromServices] IUserFacade userFacade,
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
        }).WithName("GetAllUsers").WithOpenApi();

        userEndpoints.MapGet("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
        {
            var result = await userFacade.GetByIdAsync(id, Guid.Empty);
            return result != null ? TypedResults.Ok(result) : Results.NotFound();
        }).WithName("GetUserById").WithOpenApi();

        userEndpoints.MapPost("/", async ([FromServices] IUserFacade userFacade, UserCreateModel model) =>
        {
            var result = await userFacade.CreateAsync(model, Guid.Empty);
            return Results.Ok(result);
        })
        .AddEndpointFilter<ValidationFilter<UserCreateModel>>()
        .WithName("CreateUser")
        .WithOpenApi();

        userEndpoints.MapPut("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id, UserUpdateModel model) =>
        {
            if (id != model.Id) return Results.BadRequest("ID in URL does not match model ID.");
            var result = await userFacade.UpdateAsync(model, Guid.Empty);
            return result != null ? TypedResults.Ok(result) : Results.NotFound();
        })
        .AddEndpointFilter<ValidationFilter<UserUpdateModel>>()
        .WithName("UpdateUser")
        .WithOpenApi();

        userEndpoints.MapDelete("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
        {
            var success = await userFacade.DeleteAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        }).WithName("DeleteUser").WithOpenApi();

        userEndpoints.MapGet("/search", async ([FromServices] IUserFacade userFacade, [FromQuery] string namePart) =>
        {
            if (string.IsNullOrWhiteSpace(namePart)) return Results.BadRequest("Search parameter 'namePart' is required.");
            var results = await userFacade.SearchByNameAsync(namePart);
            return TypedResults.Ok(results);
        }).WithName("SearchUsers").WithOpenApi();

        return endpointRouteBuilder;
    }
}