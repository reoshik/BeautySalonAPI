using BeautySalonAPI.Data;
using BeautySalonAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalonAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(IUnitOfWork work) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> Get()
    {
        var items = await work.Appointments.AllAsync();
        return Ok(items.Select(x => x.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> GetById(int id)
    {
        var item = await work.Appointments.GetAsync(id);
        return Ok(item.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create(AppointmentRequest dto)
    {
        var item = dto.ToModel();
        await work.CheckReferencesAsync(item);
        work.Appointments.Add(item);
        await work.SaveAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AppointmentRequest dto)
    {
        var item = await work.Appointments.GetAsync(id);
        dto.ApplyTo(item);
        await work.CheckReferencesAsync(item);
        await work.SaveAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await work.Appointments.GetAsync(id);
        work.Appointments.Remove(item);
        await work.SaveAsync();
        return NoContent();
    }
}

