using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Ambev.DeveloperEvaluation.Domain.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands
{
    public record UpdateSaleCommand(Guid SaleId, UpdateSaleRequest Request) : IRequest<SaleDto>;

    public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, SaleDto>
    {
        private readonly ISaleRepository _repo;
        private readonly IEventPublisher _publisher;
        private readonly IMapper _mapper;

        public UpdateSaleHandler(ISaleRepository repo, IEventPublisher publisher, IMapper mapper)
        { _repo = repo; _publisher = publisher; _mapper = mapper; }

        public async Task<SaleDto> Handle(UpdateSaleCommand cmd, CancellationToken ct)
        {
            var sale = await _repo.GetByIdAsync(cmd.SaleId, ct) ?? throw new KeyNotFoundException("Sale not found");
            foreach (var i in cmd.Request.Items)
            {
                sale.UpdateItem(i.ItemId, i.Quantity, i.UnitPrice);
            }
            await _repo.UpdateAsync(sale, ct);
            await _repo.SaveChangesAsync(ct);
            await _publisher.PublishAsync(new SaleModified(sale.Id), ct);
            return _mapper.Map<SaleDto>(sale);
        }
    }
}