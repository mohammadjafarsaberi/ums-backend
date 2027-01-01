using System.ComponentModel.DataAnnotations;

namespace UMS.Dtos;

public record EnrollmentRequest(
    [Range(1, int.MaxValue)] int StudentId,
    [Range(1, int.MaxValue)] int CourseId);
