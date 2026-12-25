using Mediator;
using OnDuty.Application.Core;
using OnDuty.Application.Practice;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddMediator((MediatorOptions options) =>
{
    options.Assemblies = [typeof(Error)];
    options.ServiceLifetime = ServiceLifetime.Scoped;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // Not in development: the web app calls the API over http there, so a redirect would break it.
    app.UseHttpsRedirection();
}

app.MapHealthChecks("/api/health");

app.MapGet("/api/ping", async (string? name, IMediator mediator, CancellationToken cancellationToken) =>
{
    var result = await mediator.Send(new Ping(name ?? ""), cancellationToken);

    return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
});

app.Run();
