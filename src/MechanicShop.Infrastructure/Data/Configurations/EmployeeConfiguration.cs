using MechanicShop.Domain.Employees;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.Id);

        // FirstName stored as JSONB: {"En":"John","Ar":"جون"}
        builder.OwnsOne(e => e.FirstName, name =>
        {
            name.ToJson();
        });

        // LastName stored as JSONB: {"En":"Doe","Ar":"دو"}
        builder.OwnsOne(e => e.LastName, name =>
        {
            name.ToJson();
        });

        builder.Property(e => e.Role).HasConversion<string>().IsRequired();
    }
}