using Microsoft.AspNetCore.Mvc;

namespace NameService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NameController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]  string name)
        {
            return Ok(name);
        }
    }
}
