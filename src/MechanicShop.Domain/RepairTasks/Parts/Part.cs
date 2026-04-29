using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks.Parts;

public sealed class Part : AuditableEntity
{
    public LocalizedText Name { get; private set; } = null!;

    public decimal Cost { get; private set; }
    public int Quantity { get; private set; }

    private Part()
    { }

    private Part(Guid id, LocalizedText name, decimal cost, int quantity)
        : base(id)
    {
        Name = name;
        Cost = cost;
        Quantity = quantity;
    }

    public Result<Updated> Update(string? nameEn, string? nameAr, decimal cost, int quantity)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
        {
            return PartErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(nameAr))
        {
            return PartErrors.NameRequired;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (quantity <= 0 || quantity > 10)
        {
            return PartErrors.QuantityInvalid;
        }

        Name = new LocalizedText(nameEn.Trim(), nameAr.Trim());
        Cost = cost;
        Quantity = quantity;

        return Result.Updated;
    }

    public static Result<Part> Create(Guid id, string nameEn, string nameAr, decimal cost, int quantity)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
        {
            return PartErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(nameAr))
        {
            return PartErrors.NameRequired;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (quantity <= 0 || quantity > 10)
        {
            return PartErrors.QuantityInvalid;
        }

        return new Part(id, new LocalizedText(nameEn.Trim(), nameAr.Trim()), cost, quantity);
    }
}