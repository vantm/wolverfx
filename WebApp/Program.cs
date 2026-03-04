using JasperFx;
using Marten;
using Wolverine;
using Wolverine.FluentValidation;
using Wolverine.Http;
using Wolverine.Http.FluentValidation;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWolverine(opts =>
{
    opts.UseFluentValidation();
    opts.UseFluentValidationProblemDetail();

    opts.Policies.AutoApplyTransactions();

    opts.Policies.UseDurableLocalQueues();
});

builder.Services.AddMarten(opts =>
    {
        var connectionString = builder.Configuration.GetConnectionString("Default");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        opts.Connection(connectionString);
        opts.DatabaseSchemaName = "demo";
    })
    .IntegrateWithWolverine();

builder.Services.AddWolverineHttp();

if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.UseWolverineSoloMode();
}

var app = builder.Build();

app.MapWolverineEndpoints(opts =>
{
    opts.UseFluentValidationProblemDetailMiddleware();
    opts.UseDataAnnotationsValidationProblemDetailMiddleware();
});

if (app.Environment.IsEnvironment("Testing"))
{
    await app.RunAsync();
    return 0;
}

return await app.RunJasperFxCommands(args);