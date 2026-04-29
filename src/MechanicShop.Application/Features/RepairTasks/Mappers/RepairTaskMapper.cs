using MechanicShop.Application.Features.RepairTasks.Dtos;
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
    public static RepairTaskDto ToDto(this RepairTask entity, string language = "en")
    {
        ArgumentNullException.ThrowIfNull(entity);
        var isAr = language == "ar";

        return new RepairTaskDto
        {
            RepairTaskId = entity.Id,
            Name = isAr ? entity.Name.Ar : entity.Name.En,
            LaborCost = entity.LaborCost,
            TotalCost = entity.TotalCost,
            EstimatedDurationInMins = entity.EstimatedDurationInMins,
            Parts = entity.Parts.ToList().ConvertAll(p => p.ToDto(language))
        };
    }

    public static List<RepairTaskDto> ToDtos(this IEnumerable<RepairTask> entities, string language = "en")
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }

    public static PartDto ToDto(this Part entity, string language = "en")
    {
        ArgumentNullException.ThrowIfNull(entity);
        var isAr = language == "ar";

        return new PartDto
        {
            PartId = entity.Id,
            Name = isAr ? entity.Name.Ar : entity.Name.En,
            Cost = entity.Cost,
            Quantity = entity.Quantity
        };
    }

    public static List<PartDto> ToDtos(this IEnumerable<Part> entities, string language = "en")
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }
}