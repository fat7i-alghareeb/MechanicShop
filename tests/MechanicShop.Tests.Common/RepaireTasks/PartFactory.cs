using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks.Parts;

namespace MechanicShop.Tests.Common.RepaireTasks;

public static class PartFactory
{
    public static Result<Part> CreatePart(Guid? id = null, string? nameEn = null, string? nameAr = null, decimal? cost = null, int? quantity = null)
    {
        return Part.Create(
            id ?? Guid.NewGuid(),
            nameEn ?? "Brake Pad",
            nameAr ?? "تيل الفرامل",
            cost ?? 100,
            quantity ?? 2);
    }
}