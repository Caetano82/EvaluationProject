using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Ambev.DeveloperEvaluation.Domain.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands
{
    public record CancelItemCommand(Guid SaleId, Guid ItemId) : IRequest;

    public class CancelItemHandler : IRequestHandler<CancelItemCommand>
    {
        private readonly ISaleRepository _repo;
        private readonly IEventPublisher _publisher;

        public CancelItemHandler(ISaleRepository repo, IEventPublisher publisher)
        {
            _repo = repo; _publisher = publisher;
        }

        public async Task Handle(CancelItemCommand cmd, CancellationToken ct)
        {
            var sale = await _repo.GetByIdAsync(cmd.SaleId, ct)
                       ?? throw new KeyNotFoundException("Sale not found");

            sale.CancelItem(cmd.ItemId);

            await _repo.UpdateAsync(sale, ct);
            await _repo.SaveChangesAsync(ct);
            await _publisher.PublishAsync(new ItemCancelled(sale.Id, cmd.ItemId), ct);
        }
    }
}