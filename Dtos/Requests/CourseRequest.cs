using System.ComponentModel.DataAnnotations;

namespace UMS.Dtos;

public record CourseRequest(
    [Required, MaxLength(100)] string Title,
    [Range(1, int.MaxValue)] int DepartmentId);
