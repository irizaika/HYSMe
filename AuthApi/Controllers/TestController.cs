using AuthApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("test")]
public class TestController : ControllerBase
{
    private const string PlaywrightEmailPrefix = "pw-";
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    public TestController(
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment)
    {
        _userManager = userManager;
        _environment = environment;
    }

    [HttpPost("reset-playwright-user")]
    public async Task<IActionResult> ResetPlaywrightUser([FromQuery] string email)
    {
        if (!_environment.IsDevelopment() && !_environment.IsEnvironment("Testing"))
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(email) || !email.StartsWith(PlaywrightEmailPrefix))
        {
            return BadRequest("Only Playwright test accounts can be reset.");
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Ok(new { Deleted = false });
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return Problem(
                detail: string.Join(", ", result.Errors.Select(error => error.Description)),
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return Ok(new { Deleted = true });
    }
}
