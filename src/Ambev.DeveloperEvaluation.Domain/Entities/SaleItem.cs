using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class SaleItem
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public ExternalIdentity Product { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal DiscountPercent { get; private set; } // 0, 10, 20
        public decimal Total { get; private set; }
        public bool Cancelled { get; private set; }

        protected SaleItem() { }

        public SaleItem(ExternalIdentity product, int quantity, decimal unitPrice)
        {
            Product = product ?? throw new DomainException("Product is required");
            SetQuantityAndPrice(quantity, unitPrice);
        }

        private static decimal ComputeDiscountPercent(int quantity)
        {
            if (quantity <= 0) throw new DomainException("Quantity must be > 0");
            if (quantity > 20) throw new DomainException("Cannot sell more than 20 identical items");
            if (quantity < 4) return 0m;
            if (quantity < 10) return 10m;
            return 20m; // 10..20
        }

        private void Recalculate()
        {
            DiscountPercent = ComputeDiscountPercent(Quantity);
            var factor = 1m - (DiscountPercent / 100m);
            Total = Math.Round(Quantity * UnitPrice * factor, 2, MidpointRounding.AwayFromZero);
        }

        public void SetQuantityAndPrice(int quantity, decimal unitPrice)
        {
            if (unitPrice <= 0) throw new DomainException("UnitPrice must be > 0");
            Quantity = quantity;
            UnitPrice = unitPrice;
            Recalculate();
        }

        public void Cancel()
        {
            if (Cancelled) return;
            Cancelled = true;
        }
    }
}