using System;
using System.Linq;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Sales
{
    public class CancelFlowTests
    {
        [Fact]
        public void CancelItem_ShouldExcludeFromTotal()
        {
            var c = new ExternalIdentity(Guid.NewGuid(), null, "C");
            var b = new ExternalIdentity(Guid.NewGuid(), null, "B");
            var sale = new Sale("S-1", DateTime.UtcNow, c, b);
            var item1 = sale.AddItem(new ExternalIdentity(Guid.NewGuid(), null, "P1"), 4, 100); // 360
            var item2 = sale.AddItem(new ExternalIdentity(Guid.NewGuid(), null, "P2"), 1, 50);  // 50

            sale.TotalAmount.Should().Be(410m);

            sale.CancelItem(item1.Id);
            sale.TotalAmount.Should().Be(50m);
            sale.Items.First(x => x.Id == item1.Id).Cancelled.Should().BeTrue();
        }

        [Fact]
        public void CancelSale_ShouldCancelAllItemsAndZeroTotal()
        {
            var c = new ExternalIdentity(Guid.NewGuid(), null, "C");
            var b = new ExternalIdentity(Guid.NewGuid(), null, "B");
            var sale = new Sale("S-2", DateTime.UtcNow, c, b);
            sale.AddItem(new ExternalIdentity(Guid.NewGuid(), null, "P1"), 10, 100); // 800
            sale.AddItem(new ExternalIdentity(Guid.NewGuid(), null, "P2"), 2, 50);  // 100
            sale.TotalAmount.Should().Be(900m);

            sale.CancelSale();
            sale.TotalAmount.Should().Be(0m);
            sale.Cancelled.Should().BeTrue();
            sale.Items.All(i => i.Cancelled).Should().BeTrue();
        }
    }
}