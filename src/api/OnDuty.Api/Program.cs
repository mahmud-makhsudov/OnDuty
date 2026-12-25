var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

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

app.Run();
