using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoiceById;

public sealed class GetInvoiceByIdQueryValidator : AbstractValidator<GetInvoiceByIdQuery>
{
    public GetInvoiceByIdQueryValidator()
    {
        RuleFor(request => request.InvoiceId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.InvoiceIdRequired);
    }
}