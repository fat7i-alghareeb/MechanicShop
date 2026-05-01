using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Application.Features.RepairTasks.Mappers;
using MechanicShop.Application.Features.WorkOrders.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Workorders;

namespace MechanicShop.Application.Features.WorkOrders.Mappers;

public static class WorkOrderMapper
{
    /// <summary>
    /// Mapper used by command handlers returning a WorkOrderDto after a write operation.
    /// Defaults to English. For language-aware reads, use .Select() in query handlers.
    /// </summary>
    public static WorkOrderDto ToDto(this WorkOrder entity, string language = Languages.Default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new WorkOrderDto
        {
            WorkOrderId = entity.Id,
            Spot = entity.Spot,
            StartAtUtc = entity.StartAtUtc,
            EndAtUtc = entity.EndAtUtc,
            Labor = entity.Labor is null ? null : new LaborDto
            {
                LaborId = entity.LaborId,
                Name = language switch
                {
                    Languages.Ar => $"{entity.Labor.FirstName.Ar} {entity.Labor.LastName.Ar}",
                    _ => $"{entity.Labor.FirstName.En} {entity.Labor.LastName.En}",
                }
            },
            RepairTasks = entity.RepairTasks.ToDtos(language),
            Vehicle = entity.Vehicle is null ? null : entity.Vehicle.ToDto(),
            State = entity.State,
            TotalPartCost = entity.RepairTasks.SelectMany(t => t.Parts).Sum(p => p.Cost * p.Quantity),
            TotalLaborCost = entity.RepairTasks.Sum(p => p.LaborCost),
            TotalCost = entity.RepairTasks.Sum(rt => rt.TotalCost),
            TotalDurationInMins = entity.RepairTasks.Sum(rt => (int)rt.EstimatedDurationInMins),
            InvoiceId = entity.Invoice?.Id,
            CreatedAt = entity.CreatedAtUtc
        };
    }

    public static List<WorkOrderDto> ToDtos(this IEnumerable<WorkOrder> entities, string language = Languages.Default)
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }

    public static WorkOrderListItemDto ToListItemDto(this WorkOrder entity, string language = Languages.Default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new WorkOrderListItemDto
        {
            WorkOrderId = entity.Id,
            Spot = entity.Spot,
            StartAtUtc = entity.StartAtUtc,
            EndAtUtc = entity.EndAtUtc,
            Vehicle = entity.Vehicle!.ToDto(),
            Labor = entity.Labor is null ? null : language switch
            {
                Languages.Ar => $"{entity.Labor.FirstName.Ar} {entity.Labor.LastName.Ar}",
                _ => $"{entity.Labor.FirstName.En} {entity.Labor.LastName.En}",
            },
            State = entity.State,
            RepairTasks = language switch
            {
                Languages.Ar => entity.RepairTasks.Select(rt => rt.Name.Ar).ToList(),
                _ => entity.RepairTasks.Select(rt => rt.Name.En).ToList(),
            }
        };
    }
}
