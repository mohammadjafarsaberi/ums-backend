using System.ComponentModel.DataAnnotations;

namespace UMS.Dtos;

public record StudentProfileRequest(
    [Range(1, int.MaxValue)] int StudentId,
    [MaxLength(200)] string? Address,
    [MaxLength(20)] string? Phone);
