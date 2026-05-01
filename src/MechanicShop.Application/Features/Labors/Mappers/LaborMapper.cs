using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Employees;

namespace MechanicShop.Application.Features.Labors.Mappers;

public static class LaborMapper
{
    public static LaborDto ToDto(this Employee employee, string language = Languages.Default)
    {
        return new LaborDto
        {
            LaborId = employee.Id,
            Name = employee.FullName(language)
        };
    }

    public static List<LaborDto> ToDtos(this IEnumerable<Employee> entities, string language = Languages.Default)
    {
        return [.. entities.Select(l => l.ToDto(language))];
    }
}
