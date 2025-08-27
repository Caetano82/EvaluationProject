using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Ambev.DeveloperEvaluation.Application.Sales.DTOs;

namespace Ambev.DeveloperEvaluation.Application.Sales.Queries
{
    public record GetSaleByIdQuery(Guid Id) : IRequest<SaleDto>;
    public record ListSalesQuery(int Page = 1, int PageSize = 20) : IRequest<IReadOnlyList<SaleDto>>;

    public class GetSaleByIdHandler : IRequestHandler<GetSaleByIdQuery, SaleDto>
    {
        private readonly ISaleRepository _repo; private readonly IMapper _mapper;
        public GetSaleByIdHandler(ISaleRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public async Task<SaleDto> Handle(GetSaleByIdQuery q, CancellationToken ct)
        {
            var sale = await _repo.GetByIdAsync(q.Id, ct) ?? throw new KeyNotFoundException("Sale not found");
            return _mapper.Map<SaleDto>(sale);
        }
    }

    public class ListSalesHandler : IRequestHandler<ListSalesQuery, IReadOnlyList<SaleDto>>
    {
        private readonly ISaleRepository _repo; private readonly IMapper _mapper;
        public ListSalesHandler(ISaleRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public async Task<IReadOnlyList<SaleDto>> Handle(ListSalesQuery q, CancellationToken ct)
        {
            var list = await _repo.ListAsync(q.Page, q.PageSize, ct);
            return list.Select(_mapper.Map<SaleDto>).ToList();
        }
    }
}