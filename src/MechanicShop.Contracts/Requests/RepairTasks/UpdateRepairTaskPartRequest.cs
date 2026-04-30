using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.RepairTasks;

public class UpdateRepairTaskPartRequest
{
    public Guid? PartId { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.PartEnglishNameRequired)]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.PartArabicNameRequired)]
    public string NameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.PartCostPositive)]
    [Range(1, 10000, ErrorMessage = LocalizationKeys.Validation.PartCostRange)]
    public decimal Cost { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.PartQuantityPositive)]
    [Range(1, 10, ErrorMessage = LocalizationKeys.Validation.PartQuantityRange)]
    public int Quantity { get; set; }
}