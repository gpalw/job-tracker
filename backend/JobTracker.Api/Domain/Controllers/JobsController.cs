using JobTracker.Api.Domain;
using JobTracker.Api.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController(IRepository<Job> repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Job>>> List() => await repo.ListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Job>> Get(int id)
        => await repo.GetByIdAsync(id) is { } j ? j : NotFound();

    [HttpPost]
    public async Task<ActionResult<Job>> Create([FromBody] Job input)
    {
        var created = await repo.AddAsync(input);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Job input)
    {
        var existing = await repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        existing.Title = input.Title;
        existing.TechStack = input.TechStack;
        existing.Source = input.Source;
        existing.PostedAt = input.PostedAt;
        existing.CompanyId = input.CompanyId;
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
