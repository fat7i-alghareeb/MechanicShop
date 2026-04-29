using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string NameEn,
    string NameAr,
    string PhoneNumber,
    string Email,
    List<CreateVehicleCommand> Vehicles

) : IRequest<Result<CustomerDto>>;