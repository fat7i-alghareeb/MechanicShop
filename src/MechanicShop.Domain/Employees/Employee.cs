using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Identity;

namespace MechanicShop.Domain.Employees;

public sealed class Employee : AuditableEntity
{
    public LocalizedText FirstName { get; private set; } = null!;
    public LocalizedText LastName { get; private set; } = null!;

    public Role Role { get; private set; }

    // Resolved full name for the requested language (not persisted)
    public string FullName(string lang) =>
        lang switch
        {
            Languages.Ar => $"{FirstName.Ar} {LastName.Ar}",
            _ => $"{FirstName.En} {LastName.En}",
        };

#pragma warning disable CS8618

    private Employee()
    { }

#pragma warning restore CS8618

    private Employee(Guid id, LocalizedText firstName, LocalizedText lastName, Role role)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Role = role;
    }

    public static Result<Employee> Create(Guid id, string firstNameEn, string firstNameAr, string lastNameEn, string lastNameAr, Role role)
    {
        if (id == Guid.Empty)
        {
            return EmployeeErrors.IdRequired;
        }

        if (string.IsNullOrWhiteSpace(firstNameEn))
        {
            return EmployeeErrors.FirstNameRequired;
        }

        if (string.IsNullOrWhiteSpace(firstNameAr))
        {
            return EmployeeErrors.FirstNameRequired;
        }

        if (string.IsNullOrWhiteSpace(lastNameEn))
        {
            return EmployeeErrors.LastNameRequired;
        }

        if (string.IsNullOrWhiteSpace(lastNameAr))
        {
            return EmployeeErrors.LastNameRequired;
        }

        if (!Enum.IsDefined(role))
        {
            return EmployeeErrors.RoleInvalid;
        }

        return new Employee(
            id,
            new LocalizedText(firstNameEn.Trim(), firstNameAr.Trim()),
            new LocalizedText(lastNameEn.Trim(), lastNameAr.Trim()),
            role);
    }
}