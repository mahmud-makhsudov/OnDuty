using System.Text.Json.Serialization;
using Mediator;
using OnDuty.Api.Endpoints;
using OnDuty.Application.Core;
using OnDuty.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var connectionString = builder.Configuration.GetConnectionString("OnDuty")
    ?? throw new InvalidOperationException("The connection string 'OnDuty' is missing.");

builder.Services.AddPersistence(connectionString);
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddMediator((MediatorOptions options) =>
{
    options.Assemblies = [typeof(Error)];
    options.ServiceLifetime = ServiceLifetime.Scoped;
});

// Send enums as text, for example "FrontOfHouse" instead of 0.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DemoData.SeedAsync(context, DateOnly.FromDateTime(DateTime.Now));
}
else
{
    // Not in development: the web app calls the API over http there, so a redirect would break it.
    app.UseHttpsRedirection();
}

app.MapHealthChecks("/api/health");
app.MapDutyEndpoints();
app.MapScheduleEndpoints();

app.Run();
