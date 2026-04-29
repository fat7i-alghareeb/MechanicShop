using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Employees;

public static class EmployeeErrors
{
    public static readonly Error IdRequired = Error.Validation(
        code: "Employee.Id.Required",
        description: "Employee ID is required.");

    public static readonly Error FirstNameRequired = Error.Validation(
        code: "Employee.FirstName.Required",
        description: "Employee first name (both English and Arabic) is required.");

    public static readonly Error LastNameRequired = Error.Validation(
        code: "Employee.LastName.Required",
        description: "Employee last name (both English and Arabic) is required.");

    public static readonly Error RoleInvalid = Error.Validation(
        code: "Employee.Role.Invalid",
        description: "The specified employee role is not valid.");
}