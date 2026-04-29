namespace MechanicShop.Application.Common.Interfaces;

/// <summary>
/// Provides the language resolved from the current HTTP request's
/// Accept-Language header (or the configured default).
/// Injected into query handlers to drive SQL-level bilingual projections.
/// </summary>
public interface ILanguageContext
{
    /// <summary>
    /// The resolved language code for the current request.
    /// Supported values: "en" (English), "ar" (Arabic).
    /// Defaults to "en" if no valid Accept-Language header is present.
    /// </summary>
    string Language { get; }

    /// <summary>
    /// Returns true when the resolved language is Arabic ("ar").
    /// Convenience property for use in EF Core .Select() expressions.
    /// </summary>
    bool IsArabic => Language == "ar";
}
