using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class Sale
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string SaleNumber { get; private set; }
        public DateTime SaleDate { get; private set; }
        public ExternalIdentity Customer { get; private set; }
        public ExternalIdentity Branch { get; private set; }

        private readonly List<SaleItem> _items = new();
        public IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();

        public decimal TotalAmount { get; private set; }
        public bool Cancelled { get; private set; }

        protected Sale() { }

        public Sale(string saleNumber, DateTime saleDate, ExternalIdentity customer, ExternalIdentity branch)
        {
            if (string.IsNullOrWhiteSpace(saleNumber)) throw new DomainException("SaleNumber is required");
            SaleNumber = saleNumber;
            SaleDate = saleDate;
            Customer = customer ?? throw new DomainException("Customer required");
            Branch = branch ?? throw new DomainException("Branch required");
        }

        public SaleItem AddItem(ExternalIdentity product, int quantity, decimal unitPrice)
        {
            var item = new SaleItem(product, quantity, unitPrice);
            _items.Add(item);
            RecalculateTotal();
            return item;
        }

        public void UpdateItem(Guid itemId, int quantity, decimal unitPrice)
        {
            var item = _items.FirstOrDefault(x => x.Id == itemId) ??
                throw new DomainException("Item not found");
            if (item.Cancelled) throw new DomainException("Cannot update a cancelled item");
            item.SetQuantityAndPrice(quantity, unitPrice);
            RecalculateTotal();
        }

        public void CancelItem(Guid itemId)
        {
            var item = _items.FirstOrDefault(x => x.Id == itemId) ??
                throw new DomainException("Item not found");
            item.Cancel();
            RecalculateTotal();
        }

        public void CancelSale()
        {
            if (Cancelled) return;
            Cancelled = true;
            foreach (var i in _items) i.Cancel();
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            TotalAmount = Math.Round(_items.Where(i => !i.Cancelled).Sum(i => i.Total), 2, MidpointRounding.AwayFromZero);
        }
    }
}