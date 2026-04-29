using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Infrastructure.Settings;

using Microsoft.Extensions.Options;

namespace MechanicShop.Api.Services;

/// <summary>
/// Resolves the user's requested language from the Accept-Language HTTP header.
/// Falls back to the configured DefaultLanguage when the header is absent or unsupported.
/// Registered as Scoped so it is re-evaluated on every request.
/// </summary>
public sealed class LanguageContext : ILanguageContext
{
    private static readonly HashSet<string> SupportedLanguages = ["en", "ar"];

    public string Language { get; }

    public LanguageContext(IHttpContextAccessor httpContextAccessor, IOptions<AppSettings> appSettings)
    {
        var headerValue = httpContextAccessor.HttpContext?
            .Request.Headers["Accept-Language"]
            .FirstOrDefault();

        var resolved = headerValue?.Split(',', ';', ' ')
            .Select(v => v.Trim().ToLowerInvariant())
            .FirstOrDefault(v => SupportedLanguages.Contains(v));

        Language = resolved ?? appSettings.Value.DefaultLanguage;
    }
}
