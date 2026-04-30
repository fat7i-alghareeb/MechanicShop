using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks;

public static class RepairTaskErrors
{
    public static readonly Error DuplicateName = Error.Conflict(
        code: LocalizationKeys.RepairTask.DuplicateName,
        description: "Repair task with the same name already exists.");

    public static readonly Error NameRequired = Error.Validation(
        code: LocalizationKeys.RepairTask.NameRequired,
        description: "Repair task name (both English and Arabic) is required.");

    public static readonly Error LaborCostInvalid = Error.Validation(
        code: LocalizationKeys.RepairTask.LaborCostInvalid,
        description: "Labor cost must be greater than zero.");

    public static readonly Error DurationInvalid = Error.Validation(
        code: LocalizationKeys.RepairTask.DurationInvalid,
        description: "Duration must be positive.");

    public static readonly Error NotFound = Error.NotFound(
        code: LocalizationKeys.RepairTask.NotFound,
        description: "The repair task was not found.");

    public static readonly Error InUse = Error.Conflict(
        code: LocalizationKeys.RepairTask.InUse,
        description: "Repair task is in use and cannot be modified or deleted.");

    public static readonly Error AtLeastOneRequired = Error.Validation(
        code: LocalizationKeys.RepairTask.AtLeastOneRequired,
        description: "At least one repair task is required.");
}