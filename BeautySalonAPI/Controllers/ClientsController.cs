using BeautySalonAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeautySalonAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ClientsController(AppDbContext context) : ControllerBase
{
 [HttpGet]
 public async Task<IActionResult> Get() => Ok(await context.Clients.Select(x => new { x.Id, x.Name, x.Phone }).ToListAsync());
}
