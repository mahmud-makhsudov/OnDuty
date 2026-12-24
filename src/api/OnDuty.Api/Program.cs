var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// In development the web app calls the API over http, so a redirect would break it.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// All API routes live under /api.
app.MapHealthChecks("/api/health");

app.Run();
