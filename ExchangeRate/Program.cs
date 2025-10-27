using ExchangeRate.Hubs;
using ExchangeRate.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddSingleton<CurrencyService>();

var app = builder.Build();

var currencyService = app.Services.GetRequiredService<CurrencyService>();
currencyService.Start();

app.MapGet("/", () => "CurrencyServer is running.");
app.MapHub<ExchangeHub>("/exchange");

app.Run();
