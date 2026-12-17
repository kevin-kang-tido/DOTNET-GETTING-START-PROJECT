# Connect GameStore.Api to PostgreSQL

Notes for connecting this API (.NET 11, minimal API) to the PostgreSQL container
defined in `database/Docker-compose.yaml`, using Entity Framework Core.

Currently the API stores games in an in-memory `List<GameDto>` in `Program.cs`.
Data is lost on every restart. This guide moves it into the database.

---

## 1. Start the database

Open Docker Desktop, then:

```powershell
cd database
docker compose -f Docker-compose.yaml up -d
```

Check it is running:

```powershell
docker ps
```

You should see `gamestore-postgres` on port `5432`.

Stop it (data is kept in the `gamestore-pgdata` volume):

```powershell
docker compose -f Docker-compose.yaml down
```

Stop it AND delete all data:

```powershell
docker compose -f Docker-compose.yaml down -v
```

---

## 2. Install packages

From the project folder (where `GameStore.Api.csproj` is):

```powershell
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Design
```

Install the EF command line tool once (if you do not have it):

```powershell
dotnet tool install --global dotnet-ef
```

> Package versions must match your target framework (`net11.0`). If NuGet
> cannot find a compatible version, add `--prerelease`.

---

## 3. Connection string

Add to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "GameStore": "Host=localhost;Port=5432;Database=gamestore;Username=postgres;Password=postgres"
  },
  "Logging": { ... },
  "AllowedHosts": "*"
}
```

These values must match `database/Docker-compose.yaml`
(`POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`, port).

The password is for local development only. Do not commit real passwords;
use `dotnet user-secrets` or environment variables for anything real.

---

## 4. Create the entity and DbContext

The existing `GameDto` is a record used for requests/responses. Keep it, and
add a separate entity for the database.

`Data/Game.cs`

```csharp
namespace GameStore.Api.Data;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Genre { get; set; }
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
}
```

`Data/GameStoreContext.cs`

```csharp
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public class GameStoreContext(DbContextOptions<GameStoreContext> options)
    : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
}
```

---

## 5. Register it in Program.cs

Add the usings at the top:

```csharp
using GameStore.Api.Data;
using Microsoft.EntityFrameworkCore;
```

Register the context BEFORE `builder.Build()`:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GameStoreContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GameStore")));

var app = builder.Build();
```

---

## 6. Create the database tables (migrations)

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This creates a `Migrations/` folder and the `Games` table in the `gamestore`
database. Run `dotnet ef database update` again after every new migration.

Optional: apply migrations automatically on startup (handy in development),
placed after `var app = builder.Build();`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
    db.Database.Migrate();
}
```

---

## 7. Replace the in-memory list with the database

Remove the `List<GameDto> games = [...]` block, then change each endpoint to
inject `GameStoreContext`.

```csharp
// GET all
app.MapGet("/games", async (GameStoreContext db) =>
    await db.Games
        .Select(g => new GameDto(g.Id, g.Name, g.Genre, g.Price, g.ReleaseDate))
        .ToListAsync());

// GET by id
app.MapGet("/games/{id}", async (int id, GameStoreContext db) =>
{
    var g = await db.Games.FindAsync(id);
    return g is null
        ? Results.NotFound("Game not found!")
        : Results.Ok(new GameDto(g.Id, g.Name, g.Genre, g.Price, g.ReleaseDate));
});

// POST
app.MapPost("/games", async (GameDto newGame, GameStoreContext db) =>
{
    var game = new Game
    {
        Name = newGame.Name,
        Genre = newGame.Genre,
        Price = newGame.Price,
        ReleaseDate = newGame.ReleaseDate
    };

    db.Games.Add(game);
    await db.SaveChangesAsync();

    var dto = new GameDto(game.Id, game.Name, game.Genre, game.Price, game.ReleaseDate);
    return Results.Created($"/games/{game.Id}", dto);
});

// PUT
app.MapPut("/games/{id}", async (int id, GameDto updated, GameStoreContext db) =>
{
    var game = await db.Games.FindAsync(id);
    if (game is null) return Results.NotFound("Game not found!");

    game.Name = updated.Name;
    game.Genre = updated.Genre;
    game.Price = updated.Price;
    game.ReleaseDate = updated.ReleaseDate;
    await db.SaveChangesAsync();

    return Results.Ok(new GameDto(game.Id, game.Name, game.Genre, game.Price, game.ReleaseDate));
});

// DELETE
app.MapDelete("/games/{id}", async (int id, GameStoreContext db) =>
{
    var game = await db.Games.FindAsync(id);
    if (game is null) return Results.NotFound("Game not found!");

    db.Games.Remove(game);
    await db.SaveChangesAsync();

    return Results.NoContent();
});
```

---

## 8. Run and test

```powershell
dotnet run
```

Then call `POST /games` with:

```json
{
  "name": "Elden Ring",
  "genre": "RPG",
  "price": 59.99,
  "releaseDate": "2022-02-25"
}
```

Restart the API and call `GET /games`. The game should still be there.

---

## 9. Look inside the database (optional)

```powershell
docker exec -it gamestore-postgres psql -U postgres -d gamestore
```

Useful commands inside `psql`:

```
\dt                  -- list tables
SELECT * FROM "Games";
\q                   -- quit
```

You can also connect with pgAdmin, DBeaver, or the VS Code PostgreSQL
extension using the same host, port, user, password and database.

---

## Troubleshooting

| Problem | Fix |
| --- | --- |
| `Connection refused` / cannot connect | Docker Desktop not running, or container is down. Run `docker ps`. |
| `password authentication failed` | Connection string does not match the compose file. If you changed the password after the first start, run `docker compose down -v` to reset the volume. |
| `database "gamestore" does not exist` | The volume was created before the DB name was set. Run `down -v` and `up -d` again. |
| Port 5432 already in use | Another Postgres is running locally. Change the compose mapping to `"5433:5432"` and use `Port=5433`. |
| `dotnet ef` not found | Run `dotnet tool install --global dotnet-ef`, then reopen the terminal. |
| `relation "Games" does not exist` | Migrations not applied. Run `dotnet ef database update`. |
