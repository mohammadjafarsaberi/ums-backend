using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UMS.Models;

namespace UMS.Data.Configurations;

public class StudentConfigurations : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasOne(student => student.Department)
            .WithMany(department => department.Students)
            .HasForeignKey(student => student.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
       .HasOne(student => student.Profile)
       .WithOne(profile => profile.Student)
       .HasForeignKey<StudentProfile>(profile => profile.StudentId)
       .OnDelete(DeleteBehavior.Cascade);
    }
}
