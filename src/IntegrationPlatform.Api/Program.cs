using IntegrationPlatform.Api.Data;
using IntegrationPlatform.Application.Abstractions;
using IntegrationPlatform.Application.System;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text.Json;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IQueryHandler<GetSystemStatusQuery, SystemStatusDto>, GetSystemStatusHandler>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("api/status", async(
    IQueryHandler<GetSystemStatusQuery, SystemStatusDto> handler,
    CancellationToken ct) =>
{
    var result = await handler.HandleAsync(new GetSystemStatusQuery(), ct);
    return Results.Ok(result);
});

app.MapPost("/api/auth/login", ([FromBody] LoginRequest req) =>
{
    if (req.Username == "admin" && req.Password == "admin123")
        return Results.Ok(new { token = "dev-token-" + Guid.NewGuid(), username = req.Username });

    return Results.Unauthorized();
});

app.MapPost("/api/events", async ([FromBody] EventRequest req, AppDbContext db) => {
    var errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(req.EventId))
        errors["eventId"] = ["eventId is required."];

    if (string.IsNullOrWhiteSpace(req.Type))
        errors["type"] = ["type is required."];

    if (req.Payload.ValueKind != JsonValueKind.Object)
        errors["payload"] = ["payload must be a JSON object."];

    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var evt = new IntegrationEvent
    {
        Id = Guid.NewGuid(),
        EventId = req.EventId,
        Type = req.Type,
        Payload = req.Payload.GetRawText(),
        ReceivedAtUtc = DateTime.UtcNow
    };

    db.Events.Add(evt);
    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == PostgresErrorCodes.UniqueViolation)
    {
        return Results.Ok(new { req.EventId, Status = "Duplicate", Message = "Event already received, ignored." });
    }
    return Results.Created($"/api/events/{evt.Id}", new { evt.Id, evt.EventId, evt.Status });

});

app.Run();

public record EventRequest(string EventId, string Type, JsonElement Payload);
public record LoginRequest(string Username, string Password);