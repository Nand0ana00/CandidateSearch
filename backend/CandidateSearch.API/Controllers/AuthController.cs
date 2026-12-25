using CandidateSearch.API.DTOs;
using CandidateSearch.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CandidateSearch.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request)
    {
        var result = await _auth.Register(request);

        if (result.Conflict)
            return Conflict(new { message = result.Error });

        if (result.Error != null)
            return BadRequest(new { message = result.Error });

        return StatusCode(201, result.Response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var result = await _auth.Login(request);

        if (result.Error != null)
            return Unauthorized(new { message = result.Error });

        return Ok(result.Response);
    }
}