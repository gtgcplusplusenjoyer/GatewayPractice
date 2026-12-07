using Microsoft.AspNetCore.Mvc;

namespace AgeService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgeController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int age)
        {
            return Ok($"User age - {age}");
        }
    }
}
