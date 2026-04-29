namespace MechanicShop.Domain.Common;

/// <summary>
/// A value object representing a bilingual string stored as a single JSONB column.
/// EF Core maps this via OwnsOne().ToJson() — properties must have setters for materialization.
/// </summary>
public sealed class LocalizedText
{
    public LocalizedText(string en, string ar)
    {
        En = en;
        Ar = ar;
    }

    // Parameterless constructor required by EF Core for JSONB materialization
    private LocalizedText()
    {
        En = string.Empty;
        Ar = string.Empty;
    }

    public string En { get; private set; }

    public string Ar { get; private set; }
}
