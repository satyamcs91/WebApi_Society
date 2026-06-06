using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SampleController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Hello, World!");
    }

    [HttpPost]
    [Authorize]
    public IActionResult ProtectedAction()
    {
        // This action is protected by JWT authentication
        // Only authenticated users with a valid token can access this endpoint
        return Ok("This is a protected action!");
    }
}
