using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Mapping;
using UMS.Services;

namespace UMS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(UniversityDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<ActionResult<PagedResponse<EnrollmentResponse>>> GetAll(
        [FromQuery] QueryRequest query, CancellationToken cancellationToken) =>
        db.Enrollments.ToPageResultAsync(db.Model, this, query, EnrollmentMappings.ToResponse, cancellationToken);

    [HttpGet("{studentId:int}/{courseId:int}")]
    public async Task<ActionResult<EnrollmentResponse>> GetById(int studentId, int courseId, CancellationToken cancellationToken)
    {
        var enrollment = await db.Enrollments.AsNoTracking().SingleOrDefaultAsync(
            entry => entry.StudentId == studentId && entry.CourseId == courseId, cancellationToken);
        return enrollment is null ? NotFound() : EnrollmentMappings.ToResponse(enrollment);
    }

    [HttpPost]
    public async Task<ActionResult<EnrollmentResponse>> Create(EnrollmentRequest request, CancellationToken cancellationToken)
    {
        var enrollment = EnrollmentMappings.ToModel(request);
        db.Enrollments.Add(enrollment);

        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { request.StudentId, request.CourseId },
            EnrollmentMappings.ToResponse(enrollment));
    }

    [HttpDelete("{studentId:int}/{courseId:int}")]
    public async Task<IActionResult> Delete(int studentId, int courseId, CancellationToken cancellationToken)
    {
        var enrollment = await db.Enrollments.FindAsync([studentId, courseId], cancellationToken);
        if (enrollment is null)
        {
            return NotFound();
        }

        db.Enrollments.Remove(enrollment);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
