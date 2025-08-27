using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.Domain.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.Commands
{
    public record CreateSaleCommand(CreateSaleRequest Request) : IRequest<SaleDto>;

    public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, SaleDto>
    {
        private readonly ISaleRepository _repo;
        private readonly IEventPublisher _publisher;
        private readonly IMapper _mapper;

        public CreateSaleHandler(ISaleRepository repo, IEventPublisher publisher, IMapper mapper)
        { _repo = repo; _publisher = publisher; _mapper = mapper; }

        public async Task<SaleDto> Handle(CreateSaleCommand cmd, CancellationToken ct)
        {
            var r = cmd.Request;
            var sale = new Sale(
                r.SaleNumber,
                r.SaleDate,
                new ExternalIdentity(r.CustomerId, r.CustomerCode, r.CustomerName),
                new ExternalIdentity(r.BranchId, r.BranchCode, r.BranchName)
            );
            foreach (var i in r.Items)
            {
                sale.AddItem(new ExternalIdentity(i.ProductId, i.ProductCode, i.ProductName), i.Quantity, i.UnitPrice);
            }
            await _repo.AddAsync(sale, ct);
            await _repo.SaveChangesAsync(ct);
            await _publisher.PublishAsync(new SaleCreated(sale.Id, sale.SaleNumber), ct);
            return _mapper.Map<SaleDto>(sale);
        }
    }
}