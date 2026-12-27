using System;
using System.Collections.Generic;
using System.Text;

namespace IntegrationPlatform.Application.Abstractions
{
    public interface IQueryHandler<in TQuery, TResult>
    {
        Task<TResult> HandleAsync(TQuery query, CancellationToken ct = default);
    }
}
