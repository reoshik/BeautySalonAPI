using BeautySalonAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeautySalonAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ServicesController(AppDbContext context) : ControllerBase
{
 [HttpGet]
 public async Task<IActionResult> Get() => Ok(await context.Services.Select(x => new { x.Id, x.Name, x.Price, x.DurationMinutes }).ToListAsync());
}
