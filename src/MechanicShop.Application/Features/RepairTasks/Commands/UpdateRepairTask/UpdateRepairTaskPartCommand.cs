namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask;

public sealed record UpdateRepairTaskPartCommand(
    Guid? PartId,
    string NameEn,
    string NameAr,
    decimal Cost,
    int Quantity
);