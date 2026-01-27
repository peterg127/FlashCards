using FlashCards.IdentityProvider.BL.Facades;
using FlashCards.IdentityProvider.BL.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlashCards.IdentityProvider.App.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder UseUserEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var userEndpoints = endpointRouteBuilder.MapGroup("user");

        userEndpoints.MapGet("search",
            async (
                    IAppUserFacade appUserFacade,
                    string searchString)
                => await appUserFacade.SearchAsync(searchString));

        userEndpoints.MapPost("",
            async Task<Results<Created<Guid>, BadRequest, BadRequest<string>>> (
                    IAppUserFacade appUserFacade,
                    [FromBody] AppUserCreateModel appUser)
                =>
            {
                try
                {
                    var userId = await appUserFacade.CreateAppUserAsync(appUser);
                    if (userId is not null)
                    {
                        return TypedResults.Created($"/user/{userId.Value}", userId.Value);
                    }

                    return TypedResults.BadRequest();
                }
                catch (ArgumentException e)
                {
                    return TypedResults.BadRequest(e.Message);
                    throw;
                }
            });

        userEndpoints.MapDelete(
                "/{id:guid}",
                async Task<Results<NoContent, NotFound, BadRequest<string>>> (
                    IAppUserFacade appUserFacade,
                    Guid id) =>
                {
                    try
                    {
                        var success = await appUserFacade.DeleteAsync(id);
                        return success
                            ? TypedResults.NoContent()
                            : TypedResults.NotFound();
                    }
                    catch (ArgumentException ex)
                    {
                        return TypedResults.BadRequest(ex.Message);
                    }
                })
            .WithName("DeleteAppUser");

        return endpointRouteBuilder;
    }
}