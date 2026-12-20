using BeautySalonAPI.Data;
using BeautySalonAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController(IUnitOfWork work) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceDto>>> Get()
    {
        var items = await work.Services.AllAsync();
        return Ok(items.Select(x => x.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceDto>> GetById(int id)
    {
        var item = await work.Services.GetAsync(id);
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ServiceDto>> Create(ServiceRequest dto)
    {
        var item = dto.ToModel();
        work.Services.Add(item);
        await work.SaveAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ServiceRequest dto)
    {
        var item = await work.Services.GetAsync(id);
        dto.ApplyTo(item);
        await work.SaveAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await work.Services.GetAsync(id);
        work.Services.Remove(item);
        await work.SaveAsync();
        return NoContent();
    }
}

