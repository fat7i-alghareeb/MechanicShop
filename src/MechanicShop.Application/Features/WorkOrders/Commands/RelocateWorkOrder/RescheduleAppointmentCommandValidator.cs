using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.WorkOrders.Commands.RelocateWorkOrder;

public sealed class RescheduleAppointmentCommandValidator : AbstractValidator<RelocateWorkOrderCommand>
{
    public RescheduleAppointmentCommandValidator()
    {
        RuleFor(request => request.NewStartAt)
            .Must(startAtUtc => startAtUtc > DateTimeOffset.UtcNow)
            .WithMessage(LocalizationKeys.Validation.NewStartTimeFuture);
    }
}