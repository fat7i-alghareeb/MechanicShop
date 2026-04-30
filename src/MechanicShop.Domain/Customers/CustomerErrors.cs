using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Customers;

public static class CustomerErrors
{
    public static readonly Error CustomerExists = Error.Conflict(
        code: LocalizationKeys.Customer.AlreadyExists,
        description: "A customer with this email already exists.");

    public static readonly Error NameRequired = Error.Validation(
        code: LocalizationKeys.Customer.NameRequired,
        description: "Customer name (both English and Arabic) is required.");

    public static readonly Error InvalidPhoneNumber = Error.Validation(
        code: LocalizationKeys.Customer.PhoneNumberInvalid,
        description: "Customer phone number is invalid.");

    public static readonly Error EmailRequired = Error.Validation(
        code: LocalizationKeys.Customer.EmailRequired,
        description: "Customer email is required.");

    public static readonly Error EmailInvalid = Error.Validation(
        code: LocalizationKeys.Customer.EmailInvalid,
        description: "Customer email is not a valid email address.");

    public static readonly Error NotFound = Error.NotFound(
        code: LocalizationKeys.Customer.NotFound,
        description: "The customer was not found.");

    public static readonly Error CannotDeleteCustomerWithWorkOrders = Error.Conflict(
        code: LocalizationKeys.Customer.CannotDeleteHasWorkOrders,
        description: "Cannot delete customer with existing work orders.");
}