using BeautySalonAPI.Data;
using BeautySalonAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MastersController(IUnitOfWork work) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MasterDto>>> Get()
    {
        var items = await work.Masters.AllAsync();
        return Ok(items.Select(x => x.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MasterDto>> GetById(int id)
    {
        var item = await work.Masters.GetAsync(id);
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<MasterDto>> Create(MasterRequest dto)
    {
        var item = dto.ToModel();
        work.Masters.Add(item);
        await work.SaveAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MasterRequest dto)
    {
        var item = await work.Masters.GetAsync(id);
        dto.ApplyTo(item);
        await work.SaveAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await work.Masters.GetAsync(id);
        work.Masters.Remove(item);
        await work.SaveAsync();
        return NoContent();
    }
}

