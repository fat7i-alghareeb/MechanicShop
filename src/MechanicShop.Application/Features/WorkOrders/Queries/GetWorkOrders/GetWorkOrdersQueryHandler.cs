using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Common.Models;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Application.Features.WorkOrders.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.WorkOrders.Queries.GetWorkOrders;

public class GetWorkOrdersQueryHandler(
    ILogger<GetWorkOrdersQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetWorkOrdersQuery, Result<PaginatedList<WorkOrderListItemDto>>>
{
    private readonly ILogger<GetWorkOrdersQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<PaginatedList<WorkOrderListItemDto>>> Handle(GetWorkOrdersQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract Name->>''{JsonKey}'' from JSONB columns. Full bilingual load: DISABLED.",
            nameof(GetWorkOrdersQuery), lang, lang == Languages.Ar ? "Ar" : "En");

        var workOrdersQuery = _context.WorkOrders.AsNoTracking()
            .Include(wo => wo.Vehicle!)
                .ThenInclude(v => v.Customer)
            .Include(wo => wo.Labor)
            .Include(wo => wo.RepairTasks)
            .Include(a => a.Invoice)
            .AsQueryable();

        workOrdersQuery = ApplyFilters(workOrdersQuery, query);

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            workOrdersQuery = ApplySearchTerm(workOrdersQuery, query.SearchTerm);
        }

        workOrdersQuery = ApplySorting(workOrdersQuery, query.SortColumn, query.SortDirection);

        var count = await workOrdersQuery.CountAsync(cancellationToken: ct);

        var items = await workOrdersQuery
              .Skip((query.Page - 1) * query.PageSize)
              .Take(query.PageSize)
              .Select(wo => new WorkOrderListItemDto
              {
                  WorkOrderId = wo.Id,
                  InvoiceId = wo.Invoice == null ? null : wo.Invoice.Id,
                  Spot = wo.Spot,
                  StartAtUtc = wo.StartAtUtc,
                  EndAtUtc = wo.EndAtUtc,
                  Vehicle = new VehicleDto(
                      wo.Vehicle!.Id,
                      wo.Vehicle.Make!,
                      wo.Vehicle.Model!,
                      wo.Vehicle.Year,
                      wo.Vehicle.LicensePlate!),
                  // Language-conditional JSON path projection — EF Core -> PostgreSQL ->>'Ar' / ->>'En'
                  Customer = lang == Languages.Ar
                      ? wo.Vehicle!.Customer!.Name.Ar
                      : wo.Vehicle!.Customer!.Name.En,
                  Labor = wo.Labor != null
                    ? (lang == Languages.Ar
                        ? wo.Labor.FirstName.Ar + " " + wo.Labor.LastName.Ar
                        : wo.Labor.FirstName.En + " " + wo.Labor.LastName.En)
                    : null,
                  State = wo.State,
                  RepairTasks = lang == Languages.Ar
                      ? wo.RepairTasks.Select(rt => rt.Name.Ar).ToList()
                      : wo.RepairTasks.Select(rt => rt.Name.En).ToList()
              })
            .ToListAsync(ct);

        return new PaginatedList<WorkOrderListItemDto>
        {
            Items = items,
            PageNumber = query.Page,
            PageSize = query.PageSize,
            TotalCount = count,
            TotalPages = (int)Math.Ceiling(count / (double)query.PageSize)
        };
    }

    private static IQueryable<WorkOrder> ApplyFilters(IQueryable<WorkOrder> query, GetWorkOrdersQuery searchQuery)
    {
        if (searchQuery.State.HasValue)
        {
            query = query.Where(wo => wo.State == searchQuery.State.Value);
        }

        if (searchQuery.VehicleId.HasValue && searchQuery.VehicleId != Guid.Empty)
        {
            query = query.Where(wo => wo.VehicleId == searchQuery.VehicleId.Value);
        }

        if (searchQuery.LaborId.HasValue && searchQuery.LaborId != Guid.Empty)
        {
            query = query.Where(wo => wo.LaborId == searchQuery.LaborId.Value);
        }

        if (searchQuery.StartDateFrom.HasValue)
        {
            var dateFrom = new DateTimeOffset(DateTime.SpecifyKind(searchQuery.StartDateFrom.Value, DateTimeKind.Utc), TimeSpan.Zero);
            query = query.Where(wo => wo.StartAtUtc >= dateFrom);
        }

        if (searchQuery.StartDateTo.HasValue)
        {
            var dateTo = new DateTimeOffset(DateTime.SpecifyKind(searchQuery.StartDateTo.Value, DateTimeKind.Utc), TimeSpan.Zero);
            query = query.Where(wo => wo.StartAtUtc <= dateTo);
        }

        if (searchQuery.EndDateFrom.HasValue)
        {
            var dateFrom = new DateTimeOffset(DateTime.SpecifyKind(searchQuery.EndDateFrom.Value, DateTimeKind.Utc), TimeSpan.Zero);
            query = query.Where(wo => wo.EndAtUtc >= dateFrom);
        }

        if (searchQuery.EndDateTo.HasValue)
        {
            var dateTo = new DateTimeOffset(DateTime.SpecifyKind(searchQuery.EndDateTo.Value, DateTimeKind.Utc), TimeSpan.Zero);
            query = query.Where(wo => wo.EndAtUtc <= dateTo);
        }

        if (searchQuery.Spot.HasValue)
        {
            query = query.Where(wo => wo.Spot == searchQuery.Spot.Value);
        }

        return query;
    }

    private static IQueryable<WorkOrder> ApplySearchTerm(IQueryable<WorkOrder> query, string searchTerm)
    {
        var normalized = searchTerm.Trim().ToLower();

        return query.Where(wo =>
            (wo.Vehicle != null && (
                wo.Vehicle.Make.ToLower().Contains(normalized) ||
                wo.Vehicle.Model.ToLower().Contains(normalized) ||
                wo.Vehicle.LicensePlate.ToLower().Contains(normalized)
            )) ||
            (wo.Labor != null && (
                wo.Labor.FirstName.En.ToLower().Contains(normalized) ||
                wo.Labor.LastName.En.ToLower().Contains(normalized) ||
                (wo.Labor.FirstName.En + " " + wo.Labor.LastName.En).ToLower().Contains(normalized)
            )) ||
            wo.RepairTasks.Any(rt =>
                rt.Name.En.ToLower().Contains(normalized)) ||
            wo.Id.ToString().ToLower().Contains(normalized));
    }

    private static IQueryable<WorkOrder> ApplySorting(IQueryable<WorkOrder> query, string sortColumn, string sortDirection)
    {
        var isDescending = sortDirection.Equals("desc", StringComparison.CurrentCultureIgnoreCase);

        return sortColumn.ToLower() switch
        {
            "createdat" => isDescending ? query.OrderByDescending(wo => wo.CreatedAtUtc) : query.OrderBy(wo => wo.CreatedAtUtc),
            "updatedat" => isDescending ? query.OrderByDescending(wo => wo.LastModifiedUtc) : query.OrderBy(wo => wo.LastModifiedUtc),
            "startat" => isDescending ? query.OrderByDescending(wo => wo.StartAtUtc) : query.OrderBy(wo => wo.StartAtUtc),
            "endat" => isDescending ? query.OrderByDescending(wo => wo.EndAtUtc) : query.OrderBy(wo => wo.EndAtUtc),
            "state" => isDescending ? query.OrderByDescending(wo => wo.State) : query.OrderBy(wo => wo.State),
            "spot" => isDescending ? query.OrderByDescending(wo => wo.Spot) : query.OrderBy(wo => wo.Spot),
            "total" => isDescending ? query.OrderByDescending(wo => wo.Total) : query.OrderBy(wo => wo.Total),
            "vehicleid" => isDescending ? query.OrderByDescending(wo => wo.VehicleId) : query.OrderBy(wo => wo.VehicleId),
            "laborid" => isDescending ? query.OrderByDescending(wo => wo.LaborId) : query.OrderBy(wo => wo.LaborId),
            _ => query.OrderByDescending(wo => wo.CreatedAtUtc) // Default sorting
        };
    }
}