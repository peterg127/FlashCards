using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FlashCardsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<CardMapper>();
builder.Services.AddSingleton<UserMapper>();

// Treba zrobit installer na DAL A BL a dat tam vsetok tento bordel
builder.Services.AddScoped<CardRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<IEntityMapper<CardEntity>, FlashCards.Api.DAL.Mappers.CardEntityMapper>();
builder.Services.AddScoped<IEntityMapper<UserEntity>, FlashCards.Api.DAL.Mappers.UserEntityMapper>();
builder.Services.AddScoped<ICardFacade, CardFacade>();
builder.Services.AddScoped<IUserFacade, UserFacade>();

// TOtotk tiez nejako inak podla cookbooku zatial aby slo
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// Tuto vsetko mui uz but zaregistrovane
var app = builder.Build();

// Nieco z chata ze ci sme v produkcii alebo v develper mode
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



// PRvy endpoint na karty A CRUD operacie

var cards = app.MapGroup("/api/cards");

// GET /api/cards
cards.MapGet("/", async ([FromServices] ICardFacade cardFacade) =>
{
    var result = await cardFacade.GetAllAsync();
    return Results.Ok(result);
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



////////USERS CRUD operacie ednpointy






var users = app.MapGroup("/api/users");

users.MapGet("/", async (
        [FromServices] IUserFacade userFacade,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromQuery] bool? ascending,
        [FromQuery] string? roleEquals,
        [FromQuery] string[]? sortFields
    ) =>
    {
        var result = await userFacade.GetAllAsync(page, pageSize, ascending, roleEquals, sortFields);
        return Results.Ok(result);
    })
    .WithName("GetAllUsers")
    .WithOpenApi();

// GET BY ID
users.MapGet("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id) =>
    {
        var result = await userFacade.GetByIdAsync(id);
        return result != null ? Results.Ok(result) : Results.NotFound();
    })
    .WithName("GetUserById")
    .WithOpenApi();

// POST
users.MapPost("/", async ([FromServices] IUserFacade userFacade, UserCreateModel model) =>
    {
        var result = await userFacade.CreateAsync(model);
        return Results.Created($"/api/users/{result.Id}", result);
    })
    .WithName("CreateUser")
    .WithOpenApi();

// PUT
users.MapPut("/{id:guid}", async ([FromServices] IUserFacade userFacade, Guid id, UserUpdateModel model) =>
    {
        if (id != model.Id)
            return Results.BadRequest("ID in URL does not match model ID.");

        var result = await userFacade.UpdateAsync(model);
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

app.Run();
