using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.WorkOrders;

public class CreateWorkOrderRequest
{
    [Required(ErrorMessage = LocalizationKeys.Validation.SpotRequired)]
    [Range(0, 3, ErrorMessage = LocalizationKeys.Validation.RangeInvalid)]
    public Spot Spot { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.VehicleRequired)]
    public Guid VehicleId { get; set; }

    [MinLength(1, ErrorMessage = LocalizationKeys.Validation.AtLeastOneRepairTask)]
    public List<Guid> RepairTaskIds { get; set; } = [];

    [Required(ErrorMessage = LocalizationKeys.Validation.LaborRequired)]
    public Guid LaborId { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.StartAtRequired)]
    public DateTimeOffset StartAtUtc { get; set; }
}