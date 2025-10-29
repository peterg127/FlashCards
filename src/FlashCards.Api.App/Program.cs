using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.DAL;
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
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
ConfigureDependencies(builder.Services, builder.Configuration);

void ConfigureDependencies(IServiceCollection serviceCollection, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? throw new ArgumentException("The connection string is missing");
    serviceCollection.AddInstaller<ApiDALInstaller>(connectionString);
}
builder.Services.AddScoped<ICardFacade, CardFacade>();
builder.Services.AddScoped<IUserFacade, UserFacade>();
builder.Services.AddScoped<ICardCollectionFacade, CardCollectionFacade>();
builder.Services.AddScoped<ICardResultFacade, CardResultFacade>();
builder.Services.AddScoped<IDbSeeder, DbSeeder>();
builder.Services.Configure<DALOptions>(
    builder.Configuration.GetSection("DALOptions"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var dbContext = services.GetRequiredService<FlashCardsDbContext>();

    await dbContext.Database.EnsureDeletedAsync();

    await dbContext.Database.EnsureCreatedAsync();

    var seeder = services.GetRequiredService<IDbSeeder>();
    //await seeder.SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var cards = app.MapGroup("/api/cards").WithTags("Card");

// GET /api/cards
cards.MapGet("/", async ([FromServices] ICardFacade cardFacade, [FromQuery] int page = 1, [FromQuery] int pageSize = 10 ) =>
{
    var filter = new CardFilter
    {
        WithCardCollections = false,
        WithCardResult = false
    };
    var query =  cardFacade.GetQuery(filter);
    var pageItems = await query
        .ApplyPagination(filter)
        .ToListAsync();
    return Results.Ok(pageItems);
})
.WithName("GetAllCards")
.WithOpenApi();

// GET /api/cards/{id}
cards.MapGet("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id) =>
{
    var result = await cardFacade.GetByIdAsync(id);
    return result != null ? Results.Ok(result) : Results.NotFound();
})
.WithName("GetCardById")
.WithOpenApi();

// POST /api/cards
cards.MapPost("/", async ([FromServices] ICardFacade cardFacade, CardCreateModel model) =>
{
    var result = await cardFacade.CreateAsync(model);
    return Results.Created($"/api/cards/{result.Id}", result);
})
.WithName("CreateCard")
.WithOpenApi();

// PUT /api/cards/{id}
cards.MapPut("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id, CardUpdateModel model) =>
{
    if (id != model.Id)
        return Results.BadRequest("ID in URL does not match model ID.");

    var result = await cardFacade.UpdateAsync(model);
    return result != null ? Results.Ok(result) : Results.NotFound();
})
.WithName("UpdateCard")
.WithOpenApi();

// DELETE /api/cards/{id}
cards.MapDelete("/{id:guid}", async ([FromServices] ICardFacade cardFacade, Guid id) =>
{
    var success = await cardFacade.DeleteAsync(id);
    return success ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteCard")
.WithOpenApi();

var users = app.MapGroup("/api/users").WithTags("User");

users.MapGet("/", async (
        [FromServices] IUserFacade userFacade,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool ascending = true,
        [FromQuery] string? roleEquals = null,
        [FromQuery] string[]? sortFields = null
        ) =>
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
    var total = await query.CountAsync();
    var pageItems = await query
        .ApplyPagination(filter)       
        .ToListAsync();

    return Results.Ok(pageItems);
})
    .WithName("GetAllUsers")
    .WithOpenApi();

// GET BY ID
users.MapGet("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
    {
        var result = await userFacade.GetByIdAsync(id, Guid.Empty);
        return result != null ? Results.Ok(result) : Results.NotFound();
    })
    .WithName("GetUserById")
    .WithOpenApi();

// POST
users.MapPost("/", async ([FromServices] IUserFacade userFacade, UserCreateModel model) =>
    {
        var result = await userFacade.CreateAsync(model, Guid.Empty);
        return Results.Created($"/api/users/{result.Id}", result);
    })
    .WithName("CreateUser")
    .WithOpenApi();

// PUT
users.MapPut("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id, UserUpdateModel model) =>
    {
        if (id != model.Id)
            return Results.BadRequest("ID in URL does not match model ID.");

        var result = await userFacade.UpdateAsync(model, Guid.Empty);
        return result != null ? Results.Ok(result) : Results.NotFound();
    })
    .WithName("UpdateUser")
    .WithOpenApi();

// DELETE
users.MapDelete("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
    {
        var success = await userFacade.DeleteAsync(id);
        return success ? Results.NoContent() : Results.NotFound();
    })
    .WithName("DeleteUser")
    .WithOpenApi();

users.MapGet("/search", async (
        [FromServices] IUserFacade userFacade,
        [FromQuery] string namePart
    ) =>
    {
        if (string.IsNullOrWhiteSpace(namePart))
            return Results.BadRequest("Search parameter 'namePart' is required.");

        var results = await userFacade.SearchByNameAsync(namePart);
        return Results.Ok(results);
    })
    .WithName("SearchUsers")
    .WithOpenApi();



var cardCollections = app.MapGroup("/api/cardcollections").WithTags("CardCollection");

// GET ALL with filter
cardCollections.MapGet("/", async (
        [FromServices] ICardCollectionFacade facade,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool ascending = true,
        [FromQuery] string[]? sortFields = null,
        [FromQuery] bool filterAvailableCollections = false,
        [FromQuery] DateTime? cardsStartTime = null,
        [FromQuery] DateTime? cardsEndTime = null
    ) =>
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

    var query =  facade.GetQuery(filter, Guid.Empty);
    var total = await query.CountAsync();
    var pageItems = await query
        .ApplyPagination(filter)        // same DAL extension
        .ToListAsync();

    return Results.Ok(pageItems);
})
.WithName("GetAllCardCollections")
.WithOpenApi();

// GET BY ID
cardCollections.MapGet("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id) =>
{
    var result = await facade.GetByIdAsync(id, Guid.Empty);
    return result != null ? Results.Ok(result) : Results.NotFound();
})
.WithName("GetCardCollectionById")
.WithOpenApi();

// POST
cardCollections.MapPost("/", async ([FromServices] ICardCollectionFacade facade, CardCollectionCreateModel model) =>
{
    var result = await facade.CreateAsync(model);
    return Results.Created($"/api/cardcollections/{result.Id}", result);
})
.WithName("CreateCardCollection")
.WithOpenApi();

// PUT
cardCollections.MapPut("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id, CardCollectionUpdateModel model) =>
{
    if (id != model.Id)
        return Results.BadRequest("ID in URL does not match model ID.");

    var result = await facade.UpdateAsync(model);
    return result != null ? Results.Ok(result) : Results.NotFound();
})
.WithName("UpdateCardCollection")
.WithOpenApi();

// DELETE
cardCollections.MapDelete("/{id:guid}", async ([FromServices] ICardCollectionFacade facade, Guid id) =>
{
    var success = await facade.DeleteAsync(id);
    return success ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteCardCollection")
.WithOpenApi();

cardCollections.MapGet("/search", async (
        [FromServices] ICardCollectionFacade facade,
        [FromQuery] string? titlePart,
        [FromQuery] string? creatorNamePart
    ) =>
    {
        if (string.IsNullOrWhiteSpace(titlePart) && string.IsNullOrWhiteSpace(creatorNamePart))
            return Results.BadRequest("At least one search parameter must be provided.");

        List<CardCollectionListModel> results = [];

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

        // Optional: remove duplicates i both searches return overlapping collections
        var distinctResults = results.GroupBy(c => c.Id).Select(g => g.First()).ToList();

        return Results.Ok(distinctResults);
    })
    .WithName("SearchCardCollections")
    .WithOpenApi();


var cardResults = app.MapGroup("/api/cardresults").WithTags("CardResult");

// POST: Marks a card result as correct or incorrect, creating it if it doesn't exist
cardResults.MapPost("/", async ([FromServices] ICardResultFacade cardResultFacade, CardResultCreateModel model) =>
    {
        if (model.CardId == Guid.Empty || model.UserId == Guid.Empty || model.LectureId == Guid.Empty)
            return Results.BadRequest("CardId, UserId, and LectureId must be provided.");

        var result = await cardResultFacade.MarkCardResultAsCorrectAsync(
            model.CardId,
            model.UserId,
            model.LectureId,
            model.IsCorrect
        );

        return result ? Results.Ok(model.IsCorrect) : // 200 OK
            Results.BadRequest("Failed to mark card result as correct.");
    })
    .WithName("MarkCardResultAsCorrect")
    .WithOpenApi();


// DELETE: Delete a card result by ID
cardResults.MapDelete("/{id:guid}", async ([FromServices] ICardResultFacade cardResultFacade, Guid id) =>
    {
        var success = await cardResultFacade.DeleteAsync(id);
        return success ? Results.NoContent() : Results.NotFound();
    })
    .WithName("DeleteCardResult")
    .WithOpenApi();

app.Run();

public partial class Program
{
}