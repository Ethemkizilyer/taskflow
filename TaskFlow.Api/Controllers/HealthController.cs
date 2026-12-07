using Microsoft.AspNetCore.Mvc;

namespace TaskFlow.Api.Controller;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
	[HttpGet]
	public IActionResult GetHealth()
	{
		return Ok(new
		{
			status = "ok",
			service = "TaskFlow.Api",
			timestamp = DateTime.UtcNow
		});
	}
};