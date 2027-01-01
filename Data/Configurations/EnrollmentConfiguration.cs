using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UMS.Models;

namespace UMS.Data.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.HasKey(entry => new { entry.StudentId, entry.CourseId });

        builder.HasOne(entry => entry.Student)
            .WithMany(student => student.Enrollments)
            .HasForeignKey(entry => entry.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entry => entry.Course)
            .WithMany(course => course.Enrollments)
            .HasForeignKey(entry => entry.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
