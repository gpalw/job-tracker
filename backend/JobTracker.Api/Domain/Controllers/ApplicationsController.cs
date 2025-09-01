using JobTracker.Api.Domain;
using JobTracker.Api.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController(IRepository<Application> repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Application>>> List() => await repo.ListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Application>> Get(int id)
        => await repo.GetByIdAsync(id) is { } a ? a : NotFound();

    [HttpPost]
    public async Task<ActionResult<Application>> Create([FromBody] Application input)
    {
        input.AppliedAt = DateTime.UtcNow;
        input.UpdatedAt = DateTime.UtcNow;
        var created = await repo.AddAsync(input);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Application input)
    {
        var existing = await repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        existing.Status = input.Status;
        existing.Note = input.Note;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.JobId = input.JobId;
        await repo.UpdateAsync(existing);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await repo.DeleteAsync(existing);
        return NoContent();
    }
}
