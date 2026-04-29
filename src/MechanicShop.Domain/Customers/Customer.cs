using System.Net.Mail;
using System.Text.RegularExpressions;

using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers.Vehicles;

namespace MechanicShop.Domain.Customers;

public sealed class Customer : AuditableEntity
{
    public LocalizedText Name { get; private set; } = null!;

    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }

    private readonly List<Vehicle> _vehicles = [];
    public IEnumerable<Vehicle> Vehicles => _vehicles.AsReadOnly();

    private Customer()
    { }

    private Customer(Guid id, LocalizedText name, string phoneNumber, string email, List<Vehicle> vehicles)
        : base(id)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
        _vehicles = vehicles;
    }

    public static Result<Customer> Create(Guid id, string nameEn, string nameAr, string phoneNumber, string email, List<Vehicle> vehicles)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(nameAr))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
        {
            return CustomerErrors.InvalidPhoneNumber;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return CustomerErrors.EmailRequired;
        }

        try
        {
            _ = new MailAddress(email);
        }
        catch
        {
            return CustomerErrors.EmailInvalid;
        }

        return new Customer(id, new LocalizedText(nameEn.Trim(), nameAr.Trim()), phoneNumber, email, vehicles);
    }

    public Result<Updated> Update(string nameEn, string nameAr, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(nameAr))
        {
            return CustomerErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return CustomerErrors.EmailRequired;
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
        {
            return CustomerErrors.InvalidPhoneNumber;
        }

        Name = new LocalizedText(nameEn.Trim(), nameAr.Trim());
        Email = email;
        PhoneNumber = phoneNumber;

        return Result.Updated;
    }

    public Result<Updated> UpsertParts(List<Vehicle> incomingVehicle)
    {
        _vehicles.RemoveAll(existing => incomingVehicle.All(v => v.Id != existing.Id));

        foreach (var incoming in incomingVehicle)
        {
            var existing = _vehicles.FirstOrDefault(v => v.Id == incoming.Id);
            if (existing is null)
            {
                _vehicles.Add(incoming);
            }
            else
            {
                var updateVehicleResult = existing.Update(incoming.Make, incoming.Model, incoming.Year, incoming.LicensePlate);

                if (updateVehicleResult.IsError)
                {
                    return updateVehicleResult.Errors;
                }
            }
        }

        return Result.Updated;
    }
}
