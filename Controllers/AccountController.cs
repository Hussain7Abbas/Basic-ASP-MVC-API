using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Dtos;
using MyFirstApi.Services;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
  private readonly UserManager<AppUser> _userManager;
  private readonly SignInManager<AppUser> _signInManager;
  private readonly TokenService _tokenService;

  public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, TokenService tokenService)
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _tokenService = tokenService;
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterDto model)
  {
    var user = new AppUser { UserName = model.UserName, Name = model.Name };
    var result = await _userManager.CreateAsync(user, model.Password);

    if (!result.Succeeded)
      return BadRequest(result.Errors);

    return Ok("User registered successfully");
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginDto model)
  {
    var user = await _userManager.FindByNameAsync(model.UserName);
    if (user == null) return Unauthorized();

    var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);

    if (!result.Succeeded) return Unauthorized("Invalid login");

    var token = await _tokenService.CreateToken(user);

    return Ok(new { token, user });
  }

  [Authorize]
  [HttpGet("profile")]
  public IActionResult GetProfile()
  {
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    return Ok($"User ID from token: {userId}");
  }

  [Authorize]
  [HttpPost("logout")]
  public async Task<IActionResult> Logout()
  {
    await _signInManager.SignOutAsync();
    return Ok("Logged out successfully");
  }

  [Authorize]
  [HttpGet("me")]
  public async Task<IActionResult> GetMe()
  {
    var user = await _userManager.GetUserAsync(User);
    return Ok(user);
  }

  [Authorize]
  [HttpPut("{userId}/replace-permissions")]
  public async Task<IActionResult> ReplacePermissions([FromRoute] string userId, [FromBody] AssignPermissionsDto model)
  {
    var user = await _userManager.FindByIdAsync(userId);
    if (user == null) return NotFound();

    // remove all permissions
    var permissions = await _userManager.GetClaimsAsync(user);
    foreach (var permission in permissions)
    {
      await _userManager.RemoveClaimAsync(user, permission);
    }

    // add new permissions
    foreach (var permission in model.Permissions)
    {
      await _userManager.AddClaimAsync(user, new Claim(ClaimTypes.Role, permission));
    }

    return Ok("Permission assigned successfully");
  }

  [Authorize]
  [HttpGet("{userId}/permissions")]
  public async Task<IActionResult> GetPermissions([FromRoute] string userId)
  {
    var user = await _userManager.FindByIdAsync(userId);
    if (user == null) return NotFound();

    var permissions = await _userManager.GetClaimsAsync(user);
    return Ok(permissions.Select(p => p.Value).ToArray());
  }
}