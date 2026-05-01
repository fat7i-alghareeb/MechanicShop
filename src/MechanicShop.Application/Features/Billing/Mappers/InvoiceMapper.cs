using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Workorders.Billing;

namespace MechanicShop.Application.Features.Billing.Mappers;

public static class InvoiceMapper
{
    public static InvoiceDto ToDto(this Invoice invoice, string language = Languages.Default)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        return new InvoiceDto
        {
            InvoiceId = invoice.Id,
            WorkOrderId = invoice.WorkOrderId,
            Customer = invoice.WorkOrder!.Vehicle!.Customer!.ToDto(language),
            Vehicle = invoice.WorkOrder.Vehicle.ToDto(),
            IssuedAtUtc = invoice.IssuedAtUtc,
            Subtotal = invoice.Subtotal,
            TaxAmount = invoice.TaxAmount,
            DiscountAmount = invoice.DiscountAmount,
            Total = invoice.Total,
            PaymentStatus = invoice.Status.ToString(),
            Items = invoice.LineItems.Select(x => x.ToDto(language)).ToList()
        };
    }

    public static List<InvoiceDto> ToDtos(this IEnumerable<Invoice> entities, string language = Languages.Default)
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }

    public static InvoiceLineItemDto ToDto(this InvoiceLineItem item, string language = Languages.Default)
    {
        return new InvoiceLineItemDto
        {
            InvoiceId = item.InvoiceId,
            LineNumber = item.LineNumber,
            Description = language switch
            {
                Languages.Ar => item.Description.Ar,
                _ => item.Description.En,
            },
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            LineTotal = item.LineTotal
        };
    }

    public static List<InvoiceLineItemDto> ToDtos(this IEnumerable<InvoiceLineItem> entities, string language = Languages.Default)
    {
        return [.. entities.Select(e => e.ToDto(language))];
    }
}
