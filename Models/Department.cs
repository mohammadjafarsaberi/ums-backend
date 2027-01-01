using System.ComponentModel.DataAnnotations;

namespace UMS.Models;

public class Department : BaseEntity
{
    [MaxLength(100)]
    public required string Name { get; set; }

    public ICollection<Student> Students { get; } = new List<Student>();
    public ICollection<Course> Courses { get; } = new List<Course>();
}
