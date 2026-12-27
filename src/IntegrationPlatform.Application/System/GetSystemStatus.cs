using IntegrationPlatform.Application.Abstractions;

namespace IntegrationPlatform.Application.System;

public sealed record GetSystemStatusQuery;

public sealed record SystemStatusDto(string Service, string Status, DateTime UtcNow);

public sealed class GetSystemStatusHandler
    : IQueryHandler<GetSystemStatusQuery, SystemStatusDto>
{
    public Task<SystemStatusDto> HandleAsync(GetSystemStatusQuery query, CancellationToken ct = default)
        => Task.FromResult(new SystemStatusDto("integration-platform", "healthy", DateTime.UtcNow));
}