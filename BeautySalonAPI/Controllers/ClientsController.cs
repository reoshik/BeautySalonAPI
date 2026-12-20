using BeautySalonAPI.Data;
using BeautySalonAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController(IUnitOfWork work) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> Get()
    {
        var items = await work.Clients.AllAsync();
        return Ok(items.Select(x => x.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        var item = await work.Clients.GetAsync(id);
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(ClientRequest dto)
    {
        var item = dto.ToModel();
        work.Clients.Add(item);
        await work.SaveAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClientRequest dto)
    {
        var item = await work.Clients.GetAsync(id);
        dto.ApplyTo(item);
        await work.SaveAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await work.Clients.GetAsync(id);
        work.Clients.Remove(item);
        await work.SaveAsync();
        return NoContent();
    }
}

