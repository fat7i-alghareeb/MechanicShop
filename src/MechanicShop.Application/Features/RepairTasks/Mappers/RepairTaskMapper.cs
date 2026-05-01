using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Parts;

namespace MechanicShop.Application.Features.RepairTasks.Mappers;

public static class RepairTaskMapper
{
    /// <summary>
    /// Maps a RepairTask entity to a DTO, projecting the name
    /// in the requested language. Used by command handlers that
    /// still return a DTO after a mutation (create/get-by-id).
    /// </summary>
    public static RepairTaskDto ToDto(this RepairTask entity, string language = Languages.Default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new RepairTaskDto
        {
            RepairTaskId = entity.Id,
            Name = language switch
            {
                Languages.Ar => entity.Name.Ar,
                _ => entity.Name.En,
            },
            LaborCost = entity.LaborCost,
            TotalCost = entity.TotalCost,
            EstimatedDurationInMins = entity.EstimatedDurationInMins,
            Parts = entity.Parts.ToList().ConvertAll(p => p.ToDto(language))
        };
    }

    public static List<RepairTaskDto> ToDtos(this IEnumerable<RepairTask> entities, string language = Languages.Default)
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }

    public static PartDto ToDto(this Part entity, string language = Languages.Default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new PartDto
        {
            PartId = entity.Id,
            Name = language switch
            {
                Languages.Ar => entity.Name.Ar,
                _ => entity.Name.En,
            },
            Cost = entity.Cost,
            Quantity = entity.Quantity
        };
    }

    public static List<PartDto> ToDtos(this IEnumerable<Part> entities, string language = Languages.Default)
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }
}
