using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Employees;

public static class EmployeeErrors
{
    public static readonly Error IdRequired = Error.Validation(
        code: LocalizationKeys.Employee.IdRequired,
        description: "Employee ID is required.");

    public static readonly Error FirstNameRequired = Error.Validation(
        code: LocalizationKeys.Employee.FirstNameRequired,
        description: "Employee first name (both English and Arabic) is required.");

    public static readonly Error LastNameRequired = Error.Validation(
        code: LocalizationKeys.Employee.LastNameRequired,
        description: "Employee last name (both English and Arabic) is required.");

    public static readonly Error RoleInvalid = Error.Validation(
        code: LocalizationKeys.Employee.RoleInvalid,
        description: "The specified employee role is not valid.");
}