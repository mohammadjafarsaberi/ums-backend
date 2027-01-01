using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class Course : BaseEntity
{
    [MaxLength(100)]
    public required string Title { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();
}
