using Carter;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddSingleton<NpgsqlDataSource>(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("Default");
    ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
    return NpgsqlDataSource.Create(connectionString);
});

builder.Services.AddCarter();

var app = builder.Build();

app.MapCarter();

await app.RunAsync();