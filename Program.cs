var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.MapGet("/hello", () => Results.Json(new { mensagem = "Olá, Mundo!", data = DateTime.Now }));

app.MapPost("/hello", () => Results.Json(new { mensagem = "Olá, Mundo!", data = DateTime.Now }));

app.Run();