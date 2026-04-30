using MechanicShop.Application.Features.WorkOrders.Commands.CreateWorkOrder;
using MechanicShop.Domain.Workorders.Enums;

namespace MechanicShop.Tests.Common.WorkOrders;

public static class WorkOrderCommandFactory
{
    public static CreateWorkOrderCommand CreateCreateWorkOrderCommand(
        Spot? spot = null,
        Guid? vehicleId = null,
        DateTimeOffset? startAt = null,
        List<Guid>? repairTaskIds = null,
        Guid? laborId = null)
    {
        return new CreateWorkOrderCommand(
            spot ?? Spot.A,
            vehicleId ?? Guid.NewGuid(),
            startAt ?? new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero).AddDays(1).AddHours(9),
            repairTaskIds ?? [Guid.NewGuid()],
            laborId ?? Guid.NewGuid());
    }
}