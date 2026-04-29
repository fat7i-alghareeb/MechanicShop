using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;

namespace MechanicShop.Tests.Common.Customers;

public static class CustomerFactory
{
    public static Result<Customer> CreateCustomer(
        Guid? id = null,
        string? nameEn = null,
        string? nameAr = null,
        string? phoneNumber = null,
        string? email = null,
        List<Vehicle>? vehicles = null)
    {
        return Customer.Create(
            id ?? Guid.NewGuid(),
            nameEn ?? "Customer #1",
            nameAr ?? "عميل رقم ١",
            phoneNumber ?? "5555555555",
            email ?? "customer01@localhost",
            vehicles ?? [VehicleFactory.CreateVehicle().Value, VehicleFactory.CreateVehicle().Value]);
    }
}