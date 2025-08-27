using System;
using System.Collections.Generic;

namespace Ambev.DeveloperEvaluation.Application.Sales.DTOs
{
    public record CreateSaleItemRequest(Guid ProductId, string ProductName, string? ProductCode, int Quantity, decimal UnitPrice);
    public record CreateSaleRequest(string SaleNumber, DateTime SaleDate, Guid CustomerId, string CustomerName, string? CustomerCode, Guid BranchId, string BranchName, string? BranchCode, List<CreateSaleItemRequest> Items);

    public record UpdateSaleItemRequest(Guid ItemId, int Quantity, decimal UnitPrice);
    public record UpdateSaleRequest(List<UpdateSaleItemRequest> Items);
}