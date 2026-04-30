using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Application.Common.Errors;

public static class ApplicationErrors
{
    public static Error WorkOrderOutsideOperatingHour(DateTimeOffset startAtUtc, DateTimeOffset endAtUtc) =>
    Error.Conflict(
           LocalizationKeys.WorkOrder.OutsideOperatingHours,
           $"The WorkOrder time ({startAtUtc} ? {endAtUtc}) is outside of store operating hours.",
           startAtUtc.ToString("yyyy-MM-dd HH:mm"), endAtUtc.ToString("yyyy-MM-dd HH:mm"));

    public static Error WorkOrderNotFound => Error.NotFound(
           LocalizationKeys.WorkOrder.NotFound,
           "WorkOrder does not exist.");

    public static Error LaborOccupied =>
    Error.Conflict(
           LocalizationKeys.Employee.LaborOccupied,
           "Labor is already occupied during the requested time.");

    public static Error CustomerNotFound =>
    Error.NotFound(
           LocalizationKeys.Customer.NotFound,
           "Customer does not exist.");

    public static Error VehicleNotFound =>
    Error.NotFound(
           LocalizationKeys.Vehicle.NotFound,
           "Vehicle does not exist.");

    public static Error VehicleSchedulingConflict =>
    Error.Conflict(
            LocalizationKeys.VehicleScheduling.Conflict,
            "The vehicle already has an overlapping WorkOrder.");

    public static Error RepairTaskNotFound =>
    Error.NotFound(
            LocalizationKeys.RepairTask.NotFound,
            "Repair task does not exist.");

    public static Error WorkOrderMustBeCompletedForInvoicing =>
    Error.Conflict(
            LocalizationKeys.WorkOrder.MustBeCompletedForInvoicing,
            "WorkOrder must be in 'Completed' state to issue an invoice.");

    public static Error InvoiceNotFound => Error.NotFound(
       LocalizationKeys.Invoice.NotFound,
       "Invoice does not exist.");

    public static Error InvalidRefreshToken =>
    Error.Validation(
        LocalizationKeys.RefreshToken.ExpiryInvalid,
        "Expiry must be in the future.");

    public static readonly Error ExpiredAccessTokenInvalid = Error.Conflict(
         code: LocalizationKeys.Auth.ExpiredAccessTokenInvalid,
         description: "Expired access token is not valid.");

    public static readonly Error UserIdClaimInvalid = Error.Conflict(
        code: LocalizationKeys.Auth.UserIdClaimInvalid,
        description: "Invalid userId claim.");

    public static readonly Error RefreshTokenExpired = Error.Conflict(
        code: LocalizationKeys.Auth.RefreshTokenExpired,
        description: "Refresh token is invalid or has expired.");

    public static readonly Error UserNotFound = Error.NotFound(
        code: LocalizationKeys.Auth.UserNotFound,
        description: "User not found.");

    public static readonly Error TokenGenerationFailed = Error.Failure(
        code: LocalizationKeys.Auth.TokenGenerationFailed,
        description: "Failed to generate new JWT token.");

    public static Error LaborNotFound =>
        Error.NotFound(LocalizationKeys.Employee.LaborNotFound, "Labor does not exist.");
}