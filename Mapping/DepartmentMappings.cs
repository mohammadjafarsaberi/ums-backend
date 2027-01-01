using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Models;
namespace UMS.Mapping;

public static class DepartmentMappings
{

    public static Department ToModel(DepartmentRequest request)
    {
        return new Department
        {
            Name = request.Name
        };
    }
    public static DepartmentResponse ToResponse(Department department)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }

    public static void ApplyUpdate(Department entity, DepartmentRequest request)
    {
        entity.Name = request.Name;
    }
}
