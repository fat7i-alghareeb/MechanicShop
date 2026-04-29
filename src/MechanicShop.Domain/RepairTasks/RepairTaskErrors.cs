using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks;

public static class RepairTaskErrors
{
    public static readonly Error DuplicateName = Error.Conflict(
        code: "RepairTask.DuplicateName",
        description: "A repair task with this English name already exists.");

    public static readonly Error NameRequired = Error.Validation(
        code: "RepairTask.Name.Required",
        description: "Repair task name (both English and Arabic) is required.");

    public static readonly Error LaborCostInvalid = Error.Validation(
        code: "RepairTask.LaborCost.Invalid",
        description: "Labor cost must be greater than zero and not exceed 10,000.");

    public static readonly Error DurationInvalid = Error.Validation(
        code: "RepairTask.Duration.Invalid",
        description: "The specified duration is not a valid option.");

    public static readonly Error NotFound = Error.NotFound(
        code: "RepairTask.NotFound",
        description: "The repair task was not found.");

    public static readonly Error InUse = Error.Conflict(
        code: "RepairTask.InUse",
        description: "The repair task is currently in use by one or more work orders.");

    public static readonly Error AtLeastOneRepairTaskIsRequired = Error.Validation(
        code: "RepairTask.AtLeastOneRequired",
        description: "At least one repair task is required.");
}