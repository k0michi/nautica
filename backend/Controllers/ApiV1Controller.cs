using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
  [ApiController]
  [Route("api/v1")]
  public class ApiV1Controller : ControllerBase
  {
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
      return Ok(new { status = "ok", timestamp = DateTime.UtcNow });
    }
  }
}
