using BeautySalonAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeautySalonAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MastersController(AppDbContext context) : ControllerBase
{
 [HttpGet]
 public async Task<IActionResult> Get() => Ok(await context.Masters.Select(x => new { x.Id, x.Name, x.Specialty }).ToListAsync());
}
