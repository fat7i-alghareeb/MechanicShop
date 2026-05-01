using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Application.Features.WorkOrders.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.WorkOrders.Queries.GetWorkOrderByIdQuery;

public class GetWorkOrderByIdQueryHandler(
    ILogger<GetWorkOrderByIdQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetWorkOrderByIdQuery, Result<WorkOrderDto>>
{
    private readonly ILogger<GetWorkOrderByIdQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<WorkOrderDto>> Handle(GetWorkOrderByIdQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract JSONB fields Name->>''{JsonKey}''. Full bilingual load: DISABLED.",
            nameof(GetWorkOrderByIdQuery), lang, lang == Languages.Ar ? "Ar" : "En");

        var workOrder = await _context.WorkOrders
            .AsNoTracking()
            .Where(wo => wo.Id == query.WorkOrderId)
            .Select(wo => new WorkOrderDto
            {
                WorkOrderId = wo.Id,
                Spot = wo.Spot,
                StartAtUtc = wo.StartAtUtc,
                EndAtUtc = wo.EndAtUtc,
                State = wo.State,
                InvoiceId = wo.Invoice != null ? wo.Invoice.Id : (Guid?)null,
                CreatedAt = wo.CreatedAtUtc,
                TotalPartCost = wo.RepairTasks.SelectMany(t => t.Parts).Sum(p => p.Cost * p.Quantity),
                TotalLaborCost = wo.RepairTasks.Sum(rt => rt.LaborCost),
                TotalCost = wo.RepairTasks.Sum(rt => rt.LaborCost + rt.Parts.Sum(p => p.Cost * p.Quantity)),
                TotalDurationInMins = wo.RepairTasks.Sum(rt => (int)rt.EstimatedDurationInMins),
                Vehicle = wo.Vehicle == null ? null : new VehicleDto(
                    wo.Vehicle.Id,
                    wo.Vehicle.Make!,
                    wo.Vehicle.Model!,
                    wo.Vehicle.Year,
                    wo.Vehicle.LicensePlate!),
                Labor = wo.Labor == null ? null : new LaborDto
                {
                    LaborId = wo.LaborId,
                    Name = lang == Languages.Ar
                        ? wo.Labor.FirstName.Ar + " " + wo.Labor.LastName.Ar
                        : wo.Labor.FirstName.En + " " + wo.Labor.LastName.En
                },
                RepairTasks = wo.RepairTasks.Select(rt => new RepairTaskDto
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
                }).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (workOrder is null)
        {
            _logger.LogWarning("WorkOrder with id {WorkOrderId} was not found", query.WorkOrderId);

            return ApplicationErrors.WorkOrderNotFound;
        }

        return workOrder;
    }
}