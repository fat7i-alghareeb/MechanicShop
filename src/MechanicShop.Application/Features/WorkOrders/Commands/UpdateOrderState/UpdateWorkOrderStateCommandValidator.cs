using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.WorkOrders.Commands.UpdateOrderState;

public sealed class UpdateWorkOrderStateCommandValidator : AbstractValidator<UpdateWorkOrderStateCommand>
{
    public UpdateWorkOrderStateCommandValidator()
    {
        RuleFor(request => request.State)
            .IsInEnum()
            .WithMessage(LocalizationKeys.Validation.StatusInvalid);
    }
}