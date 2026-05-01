using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.RepairTasks.Queries.GetRepairTaskById;

public class GetRepairTaskByIdQueryHandler(
    ILogger<GetRepairTaskByIdQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetRepairTaskByIdQuery, Result<RepairTaskDto>>
{
    private readonly ILogger<GetRepairTaskByIdQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<RepairTaskDto>> Handle(GetRepairTaskByIdQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract Name->>''{JsonKey}'' from the JSONB columns. Full bilingual load: DISABLED.",
            nameof(GetRepairTaskByIdQuery), lang, lang == Languages.Ar ? "Ar" : "En");

        var repairTask = await _context.RepairTasks
            .AsNoTracking()
            .Where(rt => rt.Id == query.RepairTaskId)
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
            .FirstOrDefaultAsync(ct);

        if (repairTask is null)
        {
            _logger.LogWarning("Repair task with id {RepairTaskId} was not found", query.RepairTaskId);

            return ApplicationErrors.RepairTaskNotFound;
        }

        return repairTask;
    }
}