using System.ComponentModel.DataAnnotations;

namespace UMS.Dtos;

public record DepartmentRequest(
    [Required, MaxLength(100)] string Name);
