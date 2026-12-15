using BeautySalonAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeautySalonAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(AppDbContext context) : ControllerBase
{
 [HttpGet]
 public async Task<IActionResult> Get() => Ok(await context.Appointments.Select(x => new { x.Id, Client = x.Client.Name, Master = x.Master.Name, Service = x.Service.Name, x.Date }).ToListAsync());
}
