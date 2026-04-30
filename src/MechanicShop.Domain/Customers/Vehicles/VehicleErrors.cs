using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Customers.Vehicles;

public static class VehicleErrors
{
    public static Error MakeRequired =>
        Error.Validation(LocalizationKeys.Vehicle.MakeRequired, "Vehicle make is required");

    public static Error ModelRequired =>
        Error.Validation(LocalizationKeys.Vehicle.ModelRequired, "Vehicle model is required");

    public static Error LicensePlateRequired =>
        Error.Validation(LocalizationKeys.Vehicle.LicensePlateRequired, "Vehicle license plate is required");

    public static Error YearInvalid =>
        Error.Validation(LocalizationKeys.Vehicle.YearInvalid, "Year must be between 1886 and next year.");
}