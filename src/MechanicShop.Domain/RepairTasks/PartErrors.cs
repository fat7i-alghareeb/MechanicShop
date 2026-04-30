using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks;

public static class PartErrors
{
    public static readonly Error NameRequired = Error.Validation(
        code: LocalizationKeys.Part.NameRequired,
        description: "Part name (both English and Arabic) is required.");

    public static readonly Error CostInvalid = Error.Validation(
        code: LocalizationKeys.Part.CostInvalid,
        description: "Part cost must be greater than zero.");

    public static readonly Error QuantityInvalid = Error.Validation(
        code: LocalizationKeys.Part.QuantityInvalid,
        description: "Part quantity must be greater than zero.");
}
