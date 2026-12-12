
using GameStore.Api.GameDtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// In-memory collection
List<GameDto> games =
[
    new(
        1,
        "Street Fighter",
        "Fighting game",
        12.23M,
        new DateOnly(1992, 7, 12)
    ),
    new(
        2,
        "Minecraft",
        "Sandbox game",
        25.50M,
        new DateOnly(2011, 11, 18)
    ),
    new(
        3,
        "GTA V",
        "Action game",
        30.00M,
        new DateOnly(2013, 9, 17)
    )
];

// HOME
app.MapGet("/", () => "Hello World!");
app.MapGet("/home", () => "This is Home Page");

// ================================
// READ - GET
// ================================

// Get all games
app.MapGet("/games", () => games);

// Get game by ID
app.MapGet("/games/{id}", (int id) =>
{
    var game = games.Find(game => game.Id == id);

    if (game is null)
    {
        return Results.NotFound("Game not found!"); // return 
    }

    return Results.Ok(game);
});

// ================================
// CREATE - POST
// ================================

// 
// {
//   "name": "Elden Ring",
//   "genre": "RPG",
//   "price": 59.99,
//   "releaseDate": "2022-02-25"
// }

app.MapPost("/games", (GameDto newGame) =>
{
    var game = new GameDto(
        games.Count > 0 ? games.Max(g => g.Id) + 1 : 1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );

    games.Add(game);

    return Results.Created($"/games/{game.Id}", game);
});

// ================================
// UPDATE - PUT
// ================================

app.MapPut("/games/{id}", (int id, GameDto updatedGame) =>
{
    var index = games.FindIndex(game => game.Id == id);

    if (index == -1)
    {
        return Results.NotFound("Game not found!");
    }

    var game = new GameDto(
        id,
        updatedGame.Name,
        updatedGame.Genre,
        updatedGame.Price,
        updatedGame.ReleaseDate
    );

    games[index] = game;

    return Results.Ok(game);
});

// ================================
// DELETE - DELETE
// ================================

app.MapDelete("/games/{id}", (int id) =>
{
    var game = games.Find(game => game.Id == id);

    if (game is null)
    {
        return Results.NotFound("Game not found!");
    }

    games.Remove(game);

    return Results.NoContent();
});

app.Run();
