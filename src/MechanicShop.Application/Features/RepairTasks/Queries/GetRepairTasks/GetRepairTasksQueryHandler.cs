using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.RepairTasks.Queries.GetRepairTasks;

public class GetRepairTasksQueryHandler(
    ILogger<GetRepairTasksQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetRepairTasksQuery, Result<List<RepairTaskDto>>>
{
    private readonly ILogger<GetRepairTasksQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<List<RepairTaskDto>>> Handle(GetRepairTasksQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract Name->>''{JsonKey}'' from the JSONB columns. Full bilingual load: DISABLED.",
            nameof(GetRepairTasksQuery), lang, lang == Languages.Ar ? "Ar" : "En");

        var repairTasks = await _context.RepairTasks
            .AsNoTracking()
            .Select(rt => new RepairTaskDto
            {
                RepairTaskId = rt.Id,
                Name = lang == Languages.Ar ? rt.Name.Ar : rt.Name.En,
                LaborCost = rt.LaborCost,
                EstimatedDurationInMins = rt.EstimatedDurationInMins,
                TotalCost = rt.LaborCost + rt.Parts.Sum(p => p.Cost * p.Quantity),
                Parts = rt.Parts.Select(p => new PartDto
                {
                    PartId = p.Id,
                    Name = lang == Languages.Ar ? p.Name.Ar : p.Name.En,
                    Cost = p.Cost,
                    Quantity = p.Quantity
                }).ToList()
            })
            .ToListAsync(ct);

        return repairTasks;
    }
}