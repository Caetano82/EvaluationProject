using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Ambev.DeveloperEvaluation.Domain.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands
{
    public record CancelSaleCommand(Guid SaleId) : IRequest;

    public class CancelSaleHandler : IRequestHandler<CancelSaleCommand>
    {
        private readonly ISaleRepository _repo;
        private readonly IEventPublisher _publisher;

        public CancelSaleHandler(ISaleRepository repo, IEventPublisher publisher)
        {
            _repo = repo; _publisher = publisher;
        }

        public async Task Handle(CancelSaleCommand cmd, CancellationToken ct)
        {
            var sale = await _repo.GetByIdAsync(cmd.SaleId, ct)
                       ?? throw new KeyNotFoundException("Sale not found");

            sale.CancelSale();

            await _repo.UpdateAsync(sale, ct);
            await _repo.SaveChangesAsync(ct);
            await _publisher.PublishAsync(new SaleCancelled(sale.Id), ct);
        }
    }
}