using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Models;

namespace UMS.Mapping;

public static class CourseMappings
{
    public static Course ToModel(CourseRequest request) => new()
    {
        Title = request.Title,
        DepartmentId = request.DepartmentId
    };

    public static CourseResponse ToResponse(Course entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        DepartmentId = entity.DepartmentId,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    public static void ApplyUpdate(Course entity, CourseRequest request)
    {
        entity.Title = request.Title;
        entity.DepartmentId = request.DepartmentId;
    }
}
