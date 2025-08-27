using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.Infrastructure.Persistence.Repositories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly DbContext _ctx;
        public SaleRepository(DbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Sale sale, CancellationToken ct = default) =>
            await _ctx.Set<Sale>().AddAsync(sale, ct);

        public Task DeleteAsync(Sale sale, CancellationToken ct = default)
        { _ctx.Set<Sale>().Remove(sale); return Task.CompletedTask; }

        public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
     await _ctx.Set<Sale>()
               .Include(x => x.Items) // << usar a navegação
               .FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<IReadOnlyList<Sale>> ListAsync(int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            return await _ctx.Set<Sale>()
                .Include(x => x.Items) // << idem
                .OrderByDescending(x => x.SaleDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public Task UpdateAsync(Sale sale, CancellationToken ct = default)
        { _ctx.Set<Sale>().Update(sale); return Task.CompletedTask; }

        public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
    }
}