using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Dtos;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
  private readonly UserManager<IdentityUser> _userManager;
  private readonly SignInManager<IdentityUser> _signInManager;

  public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
  {
    _userManager = userManager;
    _signInManager = signInManager;
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterDto model)
  {
    var user = new IdentityUser { UserName = model.Email, Email = model.Email };
    var result = await _userManager.CreateAsync(user, model.Password);

    if (!result.Succeeded)
      return BadRequest(result.Errors);

    return Ok("User registered successfully");
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginDto model)
  {
    var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);

    if (!result.Succeeded)
      return Unauthorized("Invalid login attempt");

    return Ok("User logged in");
  }
}