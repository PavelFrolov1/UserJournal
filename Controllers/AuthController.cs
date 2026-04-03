using Microsoft.AspNetCore.Mvc;
using UserJournal.DTO;
using UserJournal.Services;

namespace UserJournal.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    /// <summary>
    /// Registers (or retrieves) a user by unique code and returns a JWT.
    /// </summary>
    [HttpPost("api.user.partner.rememberMe")]
    public async Task<ActionResult<TokenInfo>> RememberMe([FromQuery] string code)
    {
        var token = await _auth.RememberMeAsync(code);
        return Ok(token);
    }
}
