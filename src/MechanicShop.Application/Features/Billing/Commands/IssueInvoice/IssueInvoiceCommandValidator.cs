using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Billing.Commands.IssueInvoice;

public sealed class IssueInvoiceCommandValidator : AbstractValidator<IssueInvoiceCommand>
{
    public IssueInvoiceCommandValidator()
    {
        RuleFor(request => request.WorkOrderId)
            .NotEmpty()
            .WithErrorCode(LocalizationKeys.Validation.WorkOrderIdRequired)
            .WithMessage(LocalizationKeys.Validation.WorkOrderIdRequired);
    }
}