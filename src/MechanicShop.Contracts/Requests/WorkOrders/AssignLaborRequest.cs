using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.WorkOrders;

public class AssignLaborRequest
{
    [Required(ErrorMessage = LocalizationKeys.Validation.LaborIdRequired)]
    public string LaborId { get; set; } = string.Empty;
}