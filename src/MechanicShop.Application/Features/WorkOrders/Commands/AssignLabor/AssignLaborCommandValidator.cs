using FluentValidation;

using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.WorkOrders.Commands.AssignLabor;

public sealed class AssignLaborCommandValidator : AbstractValidator<AssignLaborCommand>
{
    public AssignLaborCommandValidator()
    {
        RuleFor(request => request.WorkOrderId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.WorkOrderIdRequired);

        RuleFor(request => request.LaborId)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.LaborIdRequired);
    }
}