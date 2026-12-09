var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// MapGet : GET 
app.MapGet("/", () => "Hello World!");

app.Run();
