using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQueryHandler(
    ILogger<GetCustomerByIdQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    private readonly ILogger<GetCustomerByIdQueryHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly ILanguageContext _languageContext = languageContext;

    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery query, CancellationToken ct)
    {
        var lang = _languageContext.Language;

        _logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract Name->>''{JsonKey}'' from the JSONB column. Full bilingual load: DISABLED.",
            nameof(GetCustomerByIdQuery), lang, lang == Languages.Ar ? "Ar" : "En");

        var customer = await _context.Customers
            .AsNoTracking()
            .Where(c => c.Id == query.CustomerId)
            .Select(c => new CustomerDto
            {
                CustomerId = c.Id,
                Name = lang == Languages.Ar ? c.Name.Ar : c.Name.En,
                Email = c.Email!,
                PhoneNumber = c.PhoneNumber!,
                Vehicles = c.Vehicles.Select(v => new VehicleDto(
                    v.Id, v.Make!, v.Model!, v.Year, v.LicensePlate!)).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (customer is null)
        {
            _logger.LogWarning("Customer with id {CustomerId} was not found", query.CustomerId);

            return Error.NotFound(
                code: "Customer_NotFound",
                description: $"Customer with id '{query.CustomerId}' was not found");
        }

        return customer;
    }
}