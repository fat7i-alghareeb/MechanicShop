using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Workorders.Billing;

public static class InvoiceLineItemErrors
{
    public static readonly Error InvoiceIdRequired = Error.Validation(
        code: LocalizationKeys.InvoiceLineItem.InvoiceIdRequired,
        description: "Invoice ID is required for a line item.");

    public static readonly Error LineNumberInvalid = Error.Validation(
        code: LocalizationKeys.InvoiceLineItem.LineNumberInvalid,
        description: "Line number must be greater than zero.");

    public static readonly Error DescriptionRequired = Error.Validation(
        code: LocalizationKeys.InvoiceLineItem.DescriptionRequired,
        description: "Description (both English and Arabic) is required for the invoice line item.");

    public static readonly Error QuantityInvalid = Error.Validation(
        code: LocalizationKeys.InvoiceLineItem.QuantityInvalid,
        description: "Quantity must be greater than zero.");

    public static readonly Error UnitPriceInvalid = Error.Validation(
        code: LocalizationKeys.InvoiceLineItem.UnitPriceInvalid,
        description: "Unit price must be greater than zero.");
}