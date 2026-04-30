using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;

namespace MechanicShop.Domain.Workorders;

public static class WorkOrderErrors
{
    public static Error WorkOrderIdRequired => Error.Validation(
        code: LocalizationKeys.WorkOrder.IdRequired,
        description: "WorkOrder Id is required");

    public static Error VehicleIdRequired => Error.Validation(
        code: LocalizationKeys.WorkOrder.VehicleIdRequired,
        description: "Vehicle Id is required");

    public static Error RepairTasksRequired => Error.Validation(
        code: LocalizationKeys.WorkOrder.RepairTasksRequired,
        description: "At least one repair task is required");

    public static Error LaborIdRequired => Error.Validation(
        code: LocalizationKeys.WorkOrder.LaborIdRequired,
        description: "Labor Id is required");

    public static Error InvalidTiming => Error.Conflict(
        code: LocalizationKeys.WorkOrder.InvalidTiming,
        description: "End time must be after start time.");

    public static Error SpotInvalid => Error.Validation(
        code: LocalizationKeys.WorkOrder.SpotInvalid,
        description: "The provided spot is invalid");

    public static Error Readonly => Error.Conflict(
        code: LocalizationKeys.WorkOrder.Readonly,
        description: "WorkOrder is read-only.");

    public static Error TimingReadonly(string id, Enums.WorkOrderState state) => Error.Conflict(
        code: LocalizationKeys.WorkOrder.TimingReadonly,
        description: $"WorkOrder '{id}': Can't Modify timing when WorkOrder status is '{state}'.",
        id, state.ToString());

    public static Error LaborIdEmpty(string id) => Error.Validation(
        code: LocalizationKeys.WorkOrder.LaborIdEmpty,
        description: $"WorkOrder '{id}': Labor Id is empty",
        id);

    public static Error StateTransitionNotAllowed(DateTimeOffset startAtUtc) => Error.Conflict(
       code: LocalizationKeys.WorkOrder.StateTransitionNotAllowed,
       description: $"State transition is not allowed before the work order’s scheduled start time {startAtUtc:yyyy-MM-dd HH:mm} UTC.",
       startAtUtc.ToString("yyyy-MM-dd HH:mm"));

    public static Error InvalidStateTransition(Enums.WorkOrderState current, Enums.WorkOrderState next) => Error.Conflict(
        code: LocalizationKeys.WorkOrder.InvalidStateTransition,
        description: $"WorkOrder Invalid State transition from '{current}' to '{next}'.",
        current.ToString(), next.ToString());

    public static Error RepairTaskAlreadyAdded => Error.Conflict(
        code: LocalizationKeys.WorkOrder.RepairTaskAlreadyAdded,
        description: "Repair task already exists.");

    public static Error InvalidStateTransitionTime => Error.Conflict(
        code: LocalizationKeys.WorkOrder.InvalidStateTransitionTime,
        description: "State transition is not allowed before the work order’s scheduled start time.");

    public static Error TooShort(int minDuration) => Error.Conflict(
        code: LocalizationKeys.WorkOrder.TooShort,
        description: $"WorkOrder duration must be at least {minDuration} minutes.",
        minDuration);

    public static Error SpotFull => Error.Conflict(
        code: LocalizationKeys.MechanicShop.SpotFull,
        description: "The selected time slot is unavailable for the requested services.");

    public static Error OutsideOperatingHours => Error.Conflict(
        code: LocalizationKeys.WorkOrder.OutsideOperatingHours,
        description: "The requested time is outside operating hours.");
}