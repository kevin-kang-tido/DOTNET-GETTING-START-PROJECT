using GameStore.Api.Data;
using GameStore.Api.Repository;
using GameStore.Api.Service;
using GameStore.Api.Service.ServiceImpl;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddDbContext<GameStoreContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GameStore")));

builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGameService, GameServiceImpl>();
builder.Services.AddControllers();

var app = builder.Build();

// Apply pending migrations on startup (development convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
    db.Database.Migrate();
}

// HOME
app.MapGet("/", () => "Hello World!");
app.MapGet("/home", () => "This is Home Page");

app.UseSerilogRequestLogging();

app.MapControllers();

app.Run();
