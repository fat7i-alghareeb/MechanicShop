using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Billing.Commands.SettleInvoice;

public sealed class SettleInvoiceCommandValidator : AbstractValidator<SettleInvoiceCommand>
{
    public SettleInvoiceCommandValidator()
    {
        RuleFor(request => request.InvoiceId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.InvoiceIdRequired);
    }
}