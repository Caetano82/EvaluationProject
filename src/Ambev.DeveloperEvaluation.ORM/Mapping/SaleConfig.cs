using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping
{
    public class SaleConfig : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> e)
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.SaleNumber).IsRequired().HasMaxLength(50);

            e.OwnsOne(x => x.Customer, ow =>
            {
                ow.Property(p => p.Id).HasColumnName("CustomerId");
                ow.Property(p => p.Code).HasMaxLength(50);
                ow.Property(p => p.Name).HasMaxLength(200);
            });

            e.OwnsOne(x => x.Branch, ow =>
            {
                ow.Property(p => p.Id).HasColumnName("BranchId");
                ow.Property(p => p.Code).HasMaxLength(50);
                ow.Property(p => p.Name).HasMaxLength(200);
            });

            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");

            // >>> FIX AQUI: mapear a navegação 'Items' usando o backing field '_items'
            e.HasMany(s => s.Items)
             .WithOne()
             .OnDelete(DeleteBehavior.Cascade);

            var nav = e.Metadata.FindNavigation(nameof(Sale.Items));
            nav.SetField("_items");
            nav.SetPropertyAccessMode(PropertyAccessMode.Field); // EF acessa direto o field
        }
    }
}
