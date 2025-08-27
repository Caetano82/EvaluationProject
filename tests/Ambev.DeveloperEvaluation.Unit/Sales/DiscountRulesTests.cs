using System;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Sales
{
    public class DiscountRulesTests
    {
        private static SaleItem Make(Guid id, int qty, decimal price)
        {
            var product = new ExternalIdentity(id, null, "Prod");
            return new SaleItem(product, qty, price);
        }

        [Theory]
        [InlineData(1, 100, 100)]
        [InlineData(3, 100, 300)]
        public void QtyBelow4_ShouldHaveNoDiscount(int qty, decimal price, decimal expectedTotal)
        {
            var item = Make(Guid.NewGuid(), qty, price);
            item.DiscountPercent.Should().Be(0m);
            item.Total.Should().Be(expectedTotal);
        }

        [Theory]
        [InlineData(4, 100, 360)] // 10% off
        [InlineData(9, 100, 810)]
        public void QtyBetween4And9_ShouldHave10Percent(int qty, decimal price, decimal expectedTotal)
        {
            var item = Make(Guid.NewGuid(), qty, price);
            item.DiscountPercent.Should().Be(10m);
            item.Total.Should().Be(expectedTotal);
        }

        [Theory]
        [InlineData(10, 100, 800)] // 20% off
        [InlineData(20, 100, 1600)]
        public void QtyBetween10And20_ShouldHave20Percent(int qty, decimal price, decimal expectedTotal)
        {
            var item = Make(Guid.NewGuid(), qty, price);
            item.DiscountPercent.Should().Be(20m);
            item.Total.Should().Be(expectedTotal);
        }

        [Fact]
        public void QtyAbove20_ShouldThrow()
        {
            var product = new ExternalIdentity(Guid.NewGuid(), null, "P");
            Action act = () => new SaleItem(product, 21, 10);
            act.Should().Throw<DomainException>();
        }
    }
}