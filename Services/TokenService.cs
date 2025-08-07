using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;

namespace MyFirstApi.Services;
public class TokenService
{
  private readonly IConfiguration _config;
  private readonly UserManager<IdentityUser> _userManager;

  public TokenService(IConfiguration config, UserManager<IdentityUser> userManager)
  {
    _config = config;
    _userManager = userManager;
  }

  public async Task<string> CreateToken(IdentityUser user)
  {
    var userRoles = await _userManager.GetRolesAsync(user);

    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email ?? throw new Exception("🚨 User email is not set"))
    };

    foreach (var role in userRoles)
    {
      claims.Add(new Claim(ClaimTypes.Role, role));
    }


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
