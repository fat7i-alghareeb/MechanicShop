using MechanicShop.Domain.RepairTasks.Parts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class PartConfiguration : IEntityTypeConfiguration<Part>
{
    public void Configure(EntityTypeBuilder<Part> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        // Name stored as JSONB: {"En":"Brake Pad","Ar":"تيل الفرامل"}
        builder.OwnsOne(p => p.Name, name =>
        {
            name.ToJson();
        });

        builder.Property(p => p.Cost)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Quantity)
               .IsRequired();
    }
}