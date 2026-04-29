using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Workorders.Billing;

public static class InvoiceLineItemErrors
{
    public static readonly Error InvoiceIdRequired = Error.Validation(
        code: "InvoiceLineItem.InvoiceId.Required",
        description: "Invoice ID is required for a line item.");

    public static readonly Error LineNumberInvalid = Error.Validation(
        code: "InvoiceLineItem.LineNumber.Invalid",
        description: "Line number must be greater than zero.");

    public static readonly Error DescriptionRequired = Error.Validation(
        code: "InvoiceLineItem.Description.Required",
        description: "Description (both English and Arabic) is required for the invoice line item.");

    public static readonly Error QuantityInvalid = Error.Validation(
        code: "InvoiceLineItem.Quantity.Invalid",
        description: "Quantity must be greater than zero.");

    public static readonly Error UnitPriceInvalid = Error.Validation(
        code: "InvoiceLineItem.UnitPrice.Invalid",
        description: "Unit price must be greater than zero.");
}