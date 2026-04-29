using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Customers;

public static class CustomerErrors
{
    public static readonly Error CustomerExists = Error.Conflict(
        code: "Customer.AlreadyExists",
        description: "A customer with this email already exists.");

    public static readonly Error NameRequired = Error.Validation(
        code: "Customer.Name.Required",
        description: "Customer name (both English and Arabic) is required.");

    public static readonly Error InvalidPhoneNumber = Error.Validation(
        code: "Customer.PhoneNumber.Invalid",
        description: "Customer phone number is invalid.");

    public static readonly Error EmailRequired = Error.Validation(
        code: "Customer.Email.Required",
        description: "Customer email is required.");

    public static readonly Error EmailInvalid = Error.Validation(
        code: "Customer.Email.Invalid",
        description: "Customer email is not a valid email address.");

    public static readonly Error NotFound = Error.NotFound(
        code: "Customer.NotFound",
        description: "The customer was not found.");

    public static readonly Error CannotDeleteCustomerWithWorkOrders = Error.Conflict(
        code: "Customer.CannotDelete.HasWorkOrders",
        description: "Cannot delete customer with existing work orders.");
}