using IntegrationPlatform.Application.Abstractions;
using IntegrationPlatform.Application.System;
using System.Net.WebSockets;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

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

app.Run();