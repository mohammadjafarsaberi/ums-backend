using System.ComponentModel.DataAnnotations;

namespace UMS.Dtos;

public record StudentRequest(
    [Required, MaxLength(100)] string Name,
    [Range(1, int.MaxValue)] int DepartmentId);
