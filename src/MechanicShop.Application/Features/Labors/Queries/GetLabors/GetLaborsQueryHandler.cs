using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Labors.Queries.GetLabors;

public class GetLaborsQueryHandler(
    ILogger<GetLaborsQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetLaborsQuery, Result<List<LaborDto>>>
{
    private readonly ILogger<GetLaborsQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<List<LaborDto>>> Handle(GetLaborsQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        var jsonKey = lang == Languages.Ar ? "Ar" : "En";
        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract FirstName->>''{JsonKey}'' and LastName->>''{JsonKey}'' from JSONB columns. Full bilingual load: DISABLED.",
            nameof(GetLaborsQuery), lang, jsonKey, jsonKey);

        var labors = await _context.Employees
            .AsNoTracking()
            .Where(e => e.Role == Role.Labor)
            .Select(e => new LaborDto
            {
                LaborId = e.Id,
                Name = lang == Languages.Ar
                    ? e.FirstName.Ar + " " + e.LastName.Ar
                    : e.FirstName.En + " " + e.LastName.En
            })
            .ToListAsync(ct);

        return labors;
    }
}