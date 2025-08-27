using System.Linq;
using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Sales.DTOs;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.Mapping
{
    public class SaleProfile : Profile
    {
        public SaleProfile()
        {
            CreateMap<SaleItem, SaleItemDto>();
            CreateMap<Sale, SaleDto>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.Items.ToList()));
        }
    }
}