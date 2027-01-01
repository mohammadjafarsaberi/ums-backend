using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UMS.Models;

namespace UMS.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder
          .HasOne(course => course.Department)
          .WithMany(department => department.Courses)
          .HasForeignKey(course => course.DepartmentId)
          .OnDelete(DeleteBehavior.Restrict);
    }
}
