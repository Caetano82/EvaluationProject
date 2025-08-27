using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping
{
    public class SaleItemConfig : IEntityTypeConfiguration<SaleItem>
    {
        public void Configure(EntityTypeBuilder<SaleItem> e)
        {
            e.HasKey(x => x.Id);
            e.OwnsOne(x => x.Product, ow =>
            {
                ow.Property(p => p.Id).HasColumnName("ProductId");
                ow.Property(p => p.Code).HasMaxLength(50);
                ow.Property(p => p.Name).HasMaxLength(200);
            });
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(x => x.Total).HasColumnType("decimal(18,2)");
        }
    }
}