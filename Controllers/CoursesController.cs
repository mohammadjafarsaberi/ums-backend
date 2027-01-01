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
public class CoursesController(UniversityDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<ActionResult<PagedResponse<CourseResponse>>> GetAll(
        [FromQuery] QueryRequest query, CancellationToken cancellationToken) =>
        db.Courses.ToPageResultAsync(
            db.Model, this, query with { SortBy = query.SortBy ?? "-id" }, CourseMappings.ToResponse, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Courses.AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);
        return entity is null ? NotFound() : CourseMappings.ToResponse(entity);
    }

    [HttpPost]
    public async Task<ActionResult<CourseResponse>> Create(CourseRequest request, CancellationToken cancellationToken)
    {
        var entity = CourseMappings.ToModel(request);

        db.Courses.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            CourseMappings.ToResponse(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CourseRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Courses.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        CourseMappings.ApplyUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Courses.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.Courses.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
