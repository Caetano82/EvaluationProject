using System;
using System.Collections.Generic;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Application.Sales.DTOs
{
    public record SaleItemDto(Guid Id, ExternalIdentity Product, int Quantity, decimal UnitPrice, decimal DiscountPercent, decimal Total, bool Cancelled);
    public record SaleDto(Guid Id, string SaleNumber, DateTime SaleDate, ExternalIdentity Customer, ExternalIdentity Branch, decimal TotalAmount, bool Cancelled, List<SaleItemDto> Items);
}