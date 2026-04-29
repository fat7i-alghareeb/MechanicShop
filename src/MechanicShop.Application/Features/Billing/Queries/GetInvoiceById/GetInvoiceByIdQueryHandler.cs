using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoiceById;

public class GetInvoiceByIdQueryHandler(
    ILogger<GetInvoiceByIdQueryHandler> logger,
    IAppDbContext context,
    ILanguageContext languageContext)
    : IRequestHandler<GetInvoiceByIdQuery, Result<InvoiceDto>>
{
    public async Task<Result<InvoiceDto>> Handle(GetInvoiceByIdQuery query, CancellationToken ct)
    {
        var lang = languageContext.Language;

        logger.LogInformation(
            "[Projection] {QueryName} — Language='{Language}'. " +
            "PostgreSQL will extract Name->>''{JsonKey}'' and Description->>''{JsonKey}'' from JSONB columns. Full bilingual load: DISABLED.",
            nameof(GetInvoiceByIdQuery), lang, lang == "ar" ? "Ar" : "En", lang == "ar" ? "Ar" : "En");

        var invoice = await context.Invoices.AsNoTracking()
            .Include(i => i.LineItems)
            .Include(i => i.WorkOrder!)
                .ThenInclude(w => w.Vehicle!)
                    .ThenInclude(v => v.Customer)
            .FirstOrDefaultAsync(i => i.Id == query.InvoiceId, ct);

        if (invoice is null)
        {
            logger.LogWarning("Invoice not found. InvoiceId: {InvoiceId}", query.InvoiceId);
            return Error.NotFound("Invoice not found.");
        }

        // Use language-aware mapper
        var isAr = lang == "ar";

        return new InvoiceDto
        {
            InvoiceId = invoice.Id,
            WorkOrderId = invoice.WorkOrderId,
            Customer = invoice.WorkOrder!.Vehicle!.Customer is null ? null : new Application.Features.Customers.Dtos.CustomerDto
            {
                CustomerId = invoice.WorkOrder.Vehicle.Customer!.Id,
                Name = isAr ? invoice.WorkOrder.Vehicle.Customer.Name.Ar : invoice.WorkOrder.Vehicle.Customer.Name.En,
                Email = invoice.WorkOrder.Vehicle.Customer.Email!,
                PhoneNumber = invoice.WorkOrder.Vehicle.Customer.PhoneNumber!,
                Vehicles = []
            },
            Vehicle = new Application.Features.Customers.Dtos.VehicleDto(
                invoice.WorkOrder.Vehicle.Id,
                invoice.WorkOrder.Vehicle.Make!,
                invoice.WorkOrder.Vehicle.Model!,
                invoice.WorkOrder.Vehicle.Year,
                invoice.WorkOrder.Vehicle.LicensePlate!),
            IssuedAtUtc = invoice.IssuedAtUtc,
            Subtotal = invoice.Subtotal,
            TaxAmount = invoice.TaxAmount,
            DiscountAmount = invoice.DiscountAmount,
            Total = invoice.Total,
            PaymentStatus = invoice.Status.ToString(),
            Items = invoice.LineItems.Select(x => new InvoiceLineItemDto
            {
                InvoiceId = x.InvoiceId,
                LineNumber = x.LineNumber,
                Description = isAr ? x.Description.Ar : x.Description.En,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = x.LineTotal
            }).ToList()
        };
    }
}