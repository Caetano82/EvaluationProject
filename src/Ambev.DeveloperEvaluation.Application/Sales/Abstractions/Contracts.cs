using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.Abstractions
{
    public interface ISaleRepository
    {
        Task<Sale?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<Sale>> ListAsync(int page = 1, int pageSize = 20, CancellationToken ct = default);
        Task AddAsync(Sale sale, CancellationToken ct = default);
        Task UpdateAsync(Sale sale, CancellationToken ct = default);
        Task DeleteAsync(Sale sale, CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }

    public interface IEventPublisher
    {
        Task PublishAsync<T>(T @event, CancellationToken ct = default);
    }
}