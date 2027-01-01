using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.Dtos;
using UMS.Dtos.Reponses;
using UMS.Mapping;

namespace UMS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(UniversityDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var students = await db.Students.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);
        var response = students.Select(StudentMappings.ToResponse).ToList();
        return Ok(new ApiResponse<StudentResponse>(response));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Students.AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);
        return entity is null ? NotFound() : StudentMappings.ToResponse(entity);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponse>> Create(StudentRequest request, CancellationToken cancellationToken)
    {
        var entity = StudentMappings.ToModel(request);

        db.Students.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            StudentMappings.ToResponse(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Students.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        StudentMappings.ApplyUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Students.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.Students.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
