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
public class StudentProfilesController(UniversityDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<ActionResult<PagedResponse<StudentProfileResponse>>> GetAll(
        [FromQuery] QueryRequest query, CancellationToken cancellationToken) =>
        db.StudentProfiles.ToPageResultAsync(db.Model, this, query, StudentProfileMappings.ToResponse, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentProfileResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await db.StudentProfiles.AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);
        return entity is null ? NotFound() : StudentProfileMappings.ToResponse(entity);
    }

    [HttpPost]
    public async Task<ActionResult<StudentProfileResponse>> Create(StudentProfileRequest request, CancellationToken cancellationToken)
    {
        var entity = StudentProfileMappings.ToModel(request);

        db.StudentProfiles.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            StudentProfileMappings.ToResponse(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentProfileRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.StudentProfiles.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        StudentProfileMappings.ApplyUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await db.StudentProfiles.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.StudentProfiles.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
