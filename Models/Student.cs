using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class Student : BaseEntity
{
    [MaxLength(100)]
    public required string Name { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public StudentProfile? Profile { get; set; }
    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();
}
