using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Models;

namespace UMS.Mapping;

public static class StudentProfileMappings
{
    public static StudentProfile ToModel(StudentProfileRequest request) => new()
    {
        StudentId = request.StudentId,
        Address = request.Address,
        Phone = request.Phone
    };

    public static StudentProfileResponse ToResponse(StudentProfile entity) => new()
    {
        Id = entity.Id,
        StudentId = entity.StudentId,
        Address = entity.Address,
        Phone = entity.Phone,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    public static void ApplyUpdate(StudentProfile entity, StudentProfileRequest request)
    {
        entity.StudentId = request.StudentId;
        entity.Address = request.Address;
        entity.Phone = request.Phone;
    }
}
