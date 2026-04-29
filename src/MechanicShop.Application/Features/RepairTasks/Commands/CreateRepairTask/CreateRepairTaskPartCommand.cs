using MechanicShop.Domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed record CreateRepairTaskPartCommand(
    string NameEn,
    string NameAr,
    decimal Cost,
    int Quantity
) : IRequest<Result<Success>>;