using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class StudentProfile : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }
}
