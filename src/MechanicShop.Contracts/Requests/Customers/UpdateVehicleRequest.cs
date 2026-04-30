using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.Customers;

public class UpdateVehicleRequest
{
    public Guid? VehicleId { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.MakeRequired)]
    public string Make { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.ModelRequired)]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.YearRequired)]
    public int Year { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.SpotRequired)]
    public string LicensePlate { get; set; } = string.Empty;
}