using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Services;
public class TokenService
{
  private readonly IConfiguration _config;
  private readonly AppDbContext _context;
  private readonly UserManager<AppUser> _userManager;

  public TokenService(IConfiguration config, AppDbContext context, UserManager<AppUser> userManager)
  {
    _config = config;
    _context = context;
    _userManager = userManager;
  }

  public async Task<string> CreateToken(AppUser user)
  {
    // generate idle user claims
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Name, user.UserName ?? throw new Exception("🚨 User name is not set"))
    };

    // get user current permissions
    var userPermissions = await _userManager.GetClaimsAsync(user);

    // add user permissions to claims
    foreach (var permission in userPermissions)
    {
      claims.Add(new Claim("permission", permission.Value));
    }

    // generate token
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? throw new Exception("🚨 Jwt: Key is not set")));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _config["Jwt:Issuer"],
        claims: claims,
        expires: DateTime.Now.AddHours(1),
        signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
