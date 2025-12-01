using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.DAL.Extensions;
using FlashCards.Api.DAL.Installers;
using FlashCards.Api.DAL.Options;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Seeds;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.CardResult;
using FlashCards.Common.Objects.Models.User;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Configure services
ConfigureCors(builder.Services);
ConfigureDependencies(builder.Services, builder.Configuration);
ConfigureOpenApiDocuments(builder.Services);

// Register facades and other services
builder.Services.AddScoped<ICardFacade, CardFacade>();
builder.Services.AddScoped<IUserFacade, UserFacade>();
builder.Services.AddScoped<ICardCollectionFacade, CardCollectionFacade>();
builder.Services.AddScoped<ICardResultFacade, CardResultFacade>();
builder.Services.AddScoped<IDbSeeder, DbSeeder>();
builder.Services.Configure<DALOptions>(builder.Configuration.GetSection("DALOptions"));

// Build app
var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IDbSeeder>();
    await seeder.SeedAsync();
}
UseCors(app);
// Middleware
UseOpenApi(app);

// Map endpoints
UseCardEndpoints(app);
UseUserEndpoints(app);
UseCardCollectionEndpoints(app);
UseCardResultEndpoints(app);

// Run app
app.Run();

void ConfigureCors(IServiceCollection services)
{
    services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod());
    });
}
void ConfigureOpenApiDocuments(IServiceCollection serviceCollection)
{
    serviceCollection.AddEndpointsApiExplorer();
    serviceCollection.AddOpenApiDocument();
}

void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? throw new ArgumentException("The connection string is missing");
    services.AddInstaller<ApiDALInstaller>(connectionString);
}

void UseCors(WebApplication app) => app.UseCors();


void UseOpenApi(WebApplication app)
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

void UseCardEndpoints(WebApplication app)
{
    var cards = app.MapGroup("/api/cards").WithTags("Card");

    cards.MapGet("/", async ([FromServices] ICardFacade cardFacade, [FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
    {
        var filter = new CardFilter { WithCardCollections = false, WithCardResult = false };
        var query = cardFacade.GetQuery(filter);
        var pageItems = await query.ApplyPagination(filter).ToListAsync();
        return TypedResults.Ok(pageItems);
    }).WithName("GetAllCards").WithOpenApi();

    cards.MapGet("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id) =>
    {
        var result = await cardFacade.GetByIdAsync(id);
        return result != null ? TypedResults.Ok(result) : Results.NotFound();
    }).WithName("GetCardById").WithOpenApi();

    cards.MapPost("/", async ([FromServices] ICardFacade cardFacade, CardCreateModel model) =>
    {
        var result = await cardFacade.CreateAsync(model);
        return Results.Created($"/api/cards/{result.Id}", result);
    }).WithName("CreateCard").WithOpenApi();

    cards.MapPut("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id, CardUpdateModel model) =>
    {
        if (id != model.Id) return Results.BadRequest("ID in URL does not match model ID.");
        var result = await cardFacade.UpdateAsync(model);
        return result != null ? TypedResults.Ok(result) : Results.NotFound();
    }).WithName("UpdateCard").WithOpenApi();

    cards.MapDelete("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id) =>
    {
        var success = await cardFacade.DeleteAsync(id);
        return success ? Results.NoContent() : Results.NotFound();
    }).WithName("DeleteCard").WithOpenApi();
}

void UseUserEndpoints(WebApplication app)
{
    var users = app.MapGroup("/api/users").WithTags("User");

    users.MapGet("/", async ([FromServices] IUserFacade userFacade,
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
        var query = userFacade.GetQuery(filter);
        var pageItems = await query.ApplyPagination(filter).ToListAsync();
        return TypedResults.Ok(pageItems);
    }).WithName("GetAllUsers").WithOpenApi();

    users.MapGet("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
    {
        var result = await userFacade.GetByIdAsync(id, Guid.Empty);
        return result != null ? TypedResults.Ok(result) : Results.NotFound();
    }).WithName("GetUserById").WithOpenApi();

    users.MapPost("/", async ([FromServices] IUserFacade userFacade, UserCreateModel model) =>
    {
        var result = await userFacade.CreateAsync(model, Guid.Empty);
        return Results.Created($"/api/users/{result.Id}", result);
    }).WithName("CreateUser").WithOpenApi();

    users.MapPut("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id, UserUpdateModel model) =>
    {
        if (id != model.Id) return Results.BadRequest("ID in URL does not match model ID.");
        var result = await userFacade.UpdateAsync(model, Guid.Empty);
        return result != null ? TypedResults.Ok(result) : Results.NotFound();
    }).WithName("UpdateUser").WithOpenApi();

    users.MapDelete("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
    {
        var success = await userFacade.DeleteAsync(id);
        return success ? Results.NoContent() : Results.NotFound();
    }).WithName("DeleteUser").WithOpenApi();

    users.MapGet("/search", async ([FromServices] IUserFacade userFacade, [FromQuery] string namePart) =>
    {
        if (string.IsNullOrWhiteSpace(namePart)) return Results.BadRequest("Search parameter 'namePart' is required.");
        var results = await userFacade.SearchByNameAsync(namePart);
        return TypedResults.Ok(results);
    }).WithName("SearchUsers").WithOpenApi();
}

// Similar methods can be created for CardCollection and CardResult endpoints
void UseCardCollectionEndpoints(WebApplication app)
{
    var collections = app.MapGroup("/api/cardcollections").WithTags("CardCollection");

    // GET all with pagination/filter
    collections.MapGet("/", async ([FromServices] ICardCollectionFacade facade,
                                   [FromQuery] int page = 1,
                                   [FromQuery] int pageSize = 10,
                                   [FromQuery] bool ascending = true,
                                   [FromQuery] string[]? sortFields = null,
                                   [FromQuery] bool filterAvailableCollections = false,
                                   [FromQuery] DateTime? cardsStartTime = null,
                                   [FromQuery] DateTime? cardsEndTime = null) =>
    {
        var filter = new CardCollectionFilter
        {
            Page = page,
            PageSize = pageSize,
            Ascending = ascending,
            SortFields = sortFields?.ToList(),
            FilterAvailableCollections = filterAvailableCollections,
            CardsStartTime = cardsStartTime,
            CardsEndTime = cardsEndTime
        };
        var query = facade.GetQuery(filter, Guid.Empty);
        var pageItems = await query.ApplyPagination(filter).ToListAsync();
        return TypedResults.Ok(pageItems);
    }).WithName("GetAllCardCollections").WithOpenApi();

    // GET by ID
    collections.MapGet("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id) =>
    {
        var result = await facade.GetByIdAsync(id, Guid.Empty);
        return result != null ? TypedResults.Ok(result) : Results.NotFound();
    }).WithName("GetCardCollectionById").WithOpenApi();

    // POST: Create new collection
    collections.MapPost("/", async ([FromServices] ICardCollectionFacade facade, CardCollectionCreateModel model) =>
    {
        var result = await facade.CreateAsync(model);
        return Results.Created($"/api/cardcollections/{result.Id}", result);
    }).WithName("CreateCardCollection").WithOpenApi();

    // PUT: Update existing collection
    collections.MapPut("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id, CardCollectionUpdateModel model) =>
    {
        if (id != model.Id) return Results.BadRequest("ID in URL does not match model ID.");
        var result = await facade.UpdateAsync(model);
        return result != null ? TypedResults.Ok(result) : Results.NotFound();
    }).WithName("UpdateCardCollection").WithOpenApi();

    // DELETE: Delete collection
    collections.MapDelete("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id) =>
    {
        var success = await facade.DeleteAsync(id);
        return success ? Results.NoContent() : Results.NotFound();
    }).WithName("DeleteCardCollection").WithOpenApi();

    // SEARCH by title or creator name
    collections.MapGet("/search", async ([FromServices] ICardCollectionFacade facade,
                                          [FromQuery] string? titlePart,
                                          [FromQuery] string? creatorNamePart) =>
    {
        if (string.IsNullOrWhiteSpace(titlePart) && string.IsNullOrWhiteSpace(creatorNamePart))
            return Results.BadRequest("At least one search parameter must be provided.");

        var results = new List<CardCollectionListModel>();

        if (!string.IsNullOrWhiteSpace(titlePart))
        {
            var byTitle = await facade.FindByTitleAsync(titlePart);
            results.AddRange(byTitle);
        }

        if (!string.IsNullOrWhiteSpace(creatorNamePart))
        {
            var byCreator = await facade.FindByCreatorNameAsync(creatorNamePart);
            results.AddRange(byCreator);
        }

        // Remove duplicates if both searches overlap
        var distinctResults = results.GroupBy(c => c.Id).Select(g => g.First()).ToList();

        return TypedResults.Ok(distinctResults);
    }).WithName("SearchCardCollections").WithOpenApi();
}

void UseCardResultEndpoints(WebApplication app)
{
    var results = app.MapGroup("/api/cardresults").WithTags("CardResult");

    results.MapPost("/", async ([FromServices] ICardResultFacade cardResultFacade, CardResultCreateModel model) =>
    {
        if (model.CardId == Guid.Empty || model.UserId == Guid.Empty || model.LectureId == Guid.Empty)
            return Results.BadRequest("CardId, UserId, and LectureId must be provided.");

        var success = await cardResultFacade.MarkCardResultAsCorrectAsync(model.CardId, model.UserId, model.LectureId, model.IsCorrect);
        return success ? TypedResults.Ok(model.IsCorrect) : Results.BadRequest("Failed to mark card result as correct.");
    }).WithName("MarkCardResultAsCorrect").WithOpenApi();

    results.MapDelete("/{id:guid}", async ([FromServices] ICardResultFacade cardResultFacade, Guid id) =>
    {
        var success = await cardResultFacade.DeleteAsync(id);
        return success ? Results.NoContent() : Results.NotFound();
    }).WithName("DeleteCardResult").WithOpenApi();
}

public partial class Program { }
