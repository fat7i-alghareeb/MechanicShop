using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;

namespace MechanicShop.Application.Features.Customers.Mappers;

public static class CustomerMapper
{
    /// <summary>
    /// Maps a Customer entity to a DTO, resolving the name in the requested language.
    /// Used only by command handlers that need to return a DTO after a mutation.
    /// Query handlers use EF Core .Select() projections directly.
    /// </summary>
    public static CustomerDto ToDto(this Customer entity, string language = "en")
    {
        ArgumentNullException.ThrowIfNull(entity);
        var isAr = language == "ar";

        return new CustomerDto
        {
            CustomerId = entity.Id,
            Name = isAr ? entity.Name.Ar : entity.Name.En,
            Email = entity.Email!,
            PhoneNumber = entity.PhoneNumber!,
            Vehicles = entity.Vehicles?.Select(v => v.ToDto()).ToList() ?? []
        };
    }

    public static List<CustomerDto> ToDtos(this IEnumerable<Customer> entities, string language = "en")
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }

    public static VehicleDto ToDto(this Vehicle entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new VehicleDto(entity.Id, entity.Make!, entity.Model!, entity.Year, entity.LicensePlate!);
    }

    public static List<VehicleDto> ToDtos(this IEnumerable<Vehicle> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }
}