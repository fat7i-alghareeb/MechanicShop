using MechanicShop.Domain.Workorders.Billing;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();

        builder.Property(i => i.IssuedAtUtc)
            .IsRequired();

        builder.Property(i => i.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.PaidAt);

        builder.Property(i => i.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Navigation(i => i.LineItems)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(i => i.LineItems, items =>
        {
            items.ToTable("InvoiceLineItems");

            items.WithOwner().HasForeignKey(i => i.InvoiceId);

            items.HasKey(i => new { i.InvoiceId, i.LineNumber });

            items.Property(i => i.LineNumber)
                 .ValueGeneratedNever();

            // EF Core limitation: OwnsMany → ToTable() cannot nest OwnsOne → ToJson().
            // Map LocalizedText as two flat columns: DescriptionEn, DescriptionAr.
            // The LocalizedText value object is preserved in the domain model.
            items.OwnsOne(i => i.Description, desc =>
            {
                desc.Property(d => d.En)
                    .HasColumnName("DescriptionEn")
                    .HasMaxLength(2000)
                    .IsRequired();

                desc.Property(d => d.Ar)
                    .HasColumnName("DescriptionAr")
                    .HasMaxLength(2000)
                    .IsRequired();
            });

            items.Property(i => i.Quantity)
                .IsRequired();

            items.Property(i => i.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();
        });
    }
}