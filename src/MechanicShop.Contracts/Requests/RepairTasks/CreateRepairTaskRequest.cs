using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.RepairTasks;

public class CreateRepairTaskRequest
{
    [Required(ErrorMessage = LocalizationKeys.Validation.EnglishTaskNameRequired)]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.ArabicTaskNameRequired)]
    public string NameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.LaborCostPositive)]
    [Range(1, 10000, ErrorMessage = LocalizationKeys.Validation.LaborCostRange)]
    public decimal LaborCost { get; set; }

    [Required(ErrorMessage = LocalizationKeys.Validation.DurationRequired)]
    public RepairDurationInMinutes? EstimatedDurationInMins { get; set; }

    [MinLength(1, ErrorMessage = LocalizationKeys.Validation.AtLeastOnePart)]
    [ValidateComplexType]
    public List<CreateRepairTaskPartRequest> Parts { get; set; } = [];
}