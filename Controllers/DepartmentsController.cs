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
public class DepartmentsController(UniversityDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<ActionResult<PagedResponse<DepartmentResponse>>> GetAll(
        [FromQuery] QueryRequest query, CancellationToken cancellationToken) =>
        db.Departments.ToPageResultAsync(db.Model, this, query, DepartmentMappings.ToResponse, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Departments.AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);
        return entity is null ? NotFound() : DepartmentMappings.ToResponse(entity);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentResponse>> Create(DepartmentRequest request, CancellationToken cancellationToken)
    {
        var entity = DepartmentMappings.ToModel(request);

        db.Departments.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            DepartmentMappings.ToResponse(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DepartmentRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Departments.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        DepartmentMappings.ApplyUpdate(entity, request);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Departments.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.Departments.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
