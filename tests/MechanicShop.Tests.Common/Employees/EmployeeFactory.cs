using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Employees;
using MechanicShop.Domain.Identity;

namespace MechanicShop.Tests.Common.Employees;

public static class EmployeeFactory
{
    public static Result<Employee> CreateEmployee(
        Guid? id = null,
        string? firstNameEn = null,
        string? firstNameAr = null,
        string? lastNameEn = null,
        string? lastNameAr = null,
        Role? role = null)
    {
        return Employee.Create(
            id ?? Guid.NewGuid(),
            firstNameEn ?? "John",
            firstNameAr ?? "جون",
            lastNameEn ?? "Doe",
            lastNameAr ?? "دو",
            role ?? Role.Labor);
    }

    public static Result<Employee> CreateLabor(Guid? id = null, string? firstNameEn = null, string? lastNameEn = null)
    {
        return CreateEmployee(
            id ?? Guid.NewGuid(),
            firstNameEn: firstNameEn ?? "John",
            firstNameAr: "جون",
            lastNameEn: lastNameEn ?? "Labor",
            lastNameAr: "ليبر",
            role: Role.Labor);
    }

    public static Result<Employee> CreateManager(Guid? id = null, string? firstNameEn = null, string? lastNameEn = null)
    {
        return CreateEmployee(
            id ?? Guid.NewGuid(),
            firstNameEn: firstNameEn ?? "John",
            firstNameAr: "جون",
            lastNameEn: lastNameEn ?? "Manager",
            lastNameAr: "مدير",
            role: Role.Manager);
    }
}