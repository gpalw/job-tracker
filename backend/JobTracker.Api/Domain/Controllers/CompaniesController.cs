using JobTracker.Api.Domain;
using JobTracker.Api.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController(IRepository<Company> repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Company>>> List() => await repo.ListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Company>> Get(int id)
        => await repo.GetByIdAsync(id) is { } c ? c : NotFound();

    [HttpPost]
    public async Task<ActionResult<Company>> Create([FromBody] Company input)
    {
        var created = await repo.AddAsync(input);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Company input)
    {
        var existing = await repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        existing.Name = input.Name;
        existing.Website = input.Website;
        existing.Location = input.Location;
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
