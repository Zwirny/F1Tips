using F1Tips.Api.Services;
using F1Tips.API.DataAccess;
using F1Tips.API.DataAccess.Model;
using F1Tips.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace F1Tips.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="userDto">The user registration data.</param>
    /// <returns>An HTTP result.</returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDto userDto)
    {
        if (await _userService.UserExists(userDto))
        {
            return BadRequest("Username already exists");
        }
        await _userService.Add(userDto);
        return Ok();
    }

    /// <summary>
    /// Checks if user exists
    /// </summary>
    /// <param name="userDto">The user registration data.</param>
    /// <returns>An HTTP result & the Jwt.</returns>

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(UserDto userDto)
    {
        if (await _userService.UserExists(userDto) == false || await _userService.ValidateCredentials(userDto) == false)
        {
            return Unauthorized("Username or password wrong");
        }
        string? token = await _userService.GenerateJwtIfCredentialsValid(userDto);
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized("Username or password is wrong.");
        }

        return Ok(token);
    }

    /// <summary>
    /// Checks
    /// </summary>
    /// <returns>Username and when the token expires</returns>
    [HttpGet("checkauthorization")]
    [Authorize(Roles = Policies.Admin)]
    public ActionResult<string> CheckAuthorization()
    {
        string? username = User.Identity?.Name;

        ClaimsIdentity identity = (ClaimsIdentity)User.Identity;
        Claim? expirationClaim = identity.Claims.FirstOrDefault(c => c.Type == "exp");
        if (expirationClaim == null)
        {
            return Unauthorized("No expiration claim found");
        }

        int expiration = int.Parse(expirationClaim.Value);
        DateTimeOffset expirationTime = DateTimeOffset.FromUnixTimeSeconds(expiration);
        expirationTime = expirationTime.ToLocalTime();
        string expirationText = expirationTime.ToString("hh:mm:ss dd MMM yyyy");
        string timezone = TimeZoneInfo.Local.StandardName;

        return Ok($"Welcome {username}. Your token expires at: {expirationText} in {timezone}");

    }

    [HttpGet("{username}")]
    [Authorize(Roles = $"{Policies.User},{Policies.Admin}")]
    public ActionResult<UserDto> GetUserByUsername(string username)
    {
        User? user = _userService.GetUserByUsername(username).Result;
        return user.ToDto();
    }
}
