using System.Text.Json.Serialization;
using CurrencyExchange.API.Services;
using DotNetEnv;
using Scalar.AspNetCore;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IQueueService, QueueService>();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "Currency Exchange API";
    options.Theme = ScalarTheme.DeepSpace;
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
