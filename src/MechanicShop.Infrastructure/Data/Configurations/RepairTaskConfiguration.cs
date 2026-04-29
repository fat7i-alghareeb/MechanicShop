using MechanicShop.Domain.RepairTasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class RepairTaskConfiguration : IEntityTypeConfiguration<RepairTask>
{
    public void Configure(EntityTypeBuilder<RepairTask> builder)
    {
        builder.HasKey(rt => rt.Id);

        builder.Property(rt => rt.Id).ValueGeneratedNever();

        // Name stored as JSONB: {"En":"Engine Oil Change","Ar":"تغيير زيت المحرك"}
        builder.OwnsOne(rt => rt.Name, name =>
        {
            name.ToJson();
        });

        builder.Property(rt => rt.EstimatedDurationInMins)
               .HasConversion<string>()
               .IsRequired();

        builder.Property(rt => rt.LaborCost)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        // Computed property — not persisted
        builder.Ignore(rt => rt.TotalCost);

        builder.HasMany(rt => rt.Parts)
               .WithOne()
               .HasForeignKey("RepairTaskId")
               .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(rt => rt.Parts)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}