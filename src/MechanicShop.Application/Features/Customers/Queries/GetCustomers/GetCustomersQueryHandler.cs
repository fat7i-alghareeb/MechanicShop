using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomers;

public class GetCustomersQueryHandler(
    ILogger<GetCustomersQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetCustomersQuery, Result<List<CustomerDto>>>
{
    private readonly ILogger<GetCustomersQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<List<CustomerDto>>> Handle(GetCustomersQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract Name->>''{JsonKey}'' from the JSONB column. Full bilingual load: DISABLED.",
            nameof(GetCustomersQuery), lang, lang == Languages.Ar ? "Ar" : "En");

        // SQL-level projection: EF Core translates Name.Ar/Name.En to PostgreSQL Name->>'Ar' / Name->>'En'
        var customers = await _context.Customers
            .AsNoTracking()
            .Select(c => new CustomerDto
            {
                CustomerId = c.Id,
                Name = lang == Languages.Ar ? c.Name.Ar : c.Name.En,
                Email = c.Email!,
                PhoneNumber = c.PhoneNumber!,
                Vehicles = c.Vehicles.Select(v => new VehicleDto(
                    v.Id, v.Make!, v.Model!, v.Year, v.LicensePlate!)).ToList()
            })
            .ToListAsync(ct);

        return customers;
    }
}