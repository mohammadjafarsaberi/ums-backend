using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Models;

namespace UMS.Mapping;

public static class EnrollmentMappings
{
    public static Enrollment ToModel(EnrollmentRequest request) => new()
    {
        StudentId = request.StudentId,
        CourseId = request.CourseId
    };

    public static EnrollmentResponse ToResponse(Enrollment entity) => new()
    {
        StudentId = entity.StudentId,
        CourseId = entity.CourseId
    };
}
