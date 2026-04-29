using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Workorders.Billing;

public sealed class InvoiceLineItem
{
#pragma warning disable CS8618

    private InvoiceLineItem()
    { }

#pragma warning restore CS8618

    private InvoiceLineItem(Guid invoiceId, int lineNumber, LocalizedText description, int quantity, decimal unitPrice)
    {
        InvoiceId = invoiceId;
        LineNumber = lineNumber;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid InvoiceId { get; }
    public int LineNumber { get; }
    public LocalizedText Description { get; private set; } = null!;
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal LineTotal => Quantity * UnitPrice;

    public static Result<InvoiceLineItem> Create(
        Guid invoiceId,
        int lineNumber,
        string descriptionEn,
        string descriptionAr,
        int quantity,
        decimal unitPrice)
    {
        if (invoiceId == Guid.Empty)
        {
            return InvoiceLineItemErrors.InvoiceIdRequired;
        }

        if (lineNumber <= 0)
        {
            return InvoiceLineItemErrors.LineNumberInvalid;
        }

        if (string.IsNullOrWhiteSpace(descriptionEn))
        {
            return InvoiceLineItemErrors.DescriptionRequired;
        }

        if (string.IsNullOrWhiteSpace(descriptionAr))
        {
            return InvoiceLineItemErrors.DescriptionRequired;
        }

        if (quantity <= 0)
        {
            return InvoiceLineItemErrors.QuantityInvalid;
        }

        if (unitPrice <= 0)
        {
            return InvoiceLineItemErrors.UnitPriceInvalid;
        }

        return new InvoiceLineItem(invoiceId, lineNumber, new LocalizedText(descriptionEn.Trim(), descriptionAr.Trim()), quantity, unitPrice);
    }
}