using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Models;

namespace UMS.Mapping;

public static class StudentMappings
{
    public static Student ToModel(StudentRequest request) => new()
    {
        Name = request.Name,
        DepartmentId = request.DepartmentId
    };

    public static StudentResponse ToResponse(Student entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        DepartmentId = entity.DepartmentId,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    public static void ApplyUpdate(Student entity, StudentRequest request)
    {
        entity.Name = request.Name;
        entity.DepartmentId = request.DepartmentId;
    }
}
