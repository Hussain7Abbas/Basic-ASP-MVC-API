using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
  [ApiController]
  [Route("[controller]")]
  public class HomeController : ControllerBase
  {
    private readonly IConfiguration _config;

    public HomeController(IConfiguration config)
    {
      _config = config;
    }

    [HttpGet("info")]
    public string GetInfo()
    {
      string title = _config["AppSettings:Title"] ?? "My First API";
      string version = _config["AppSettings:Version"] ?? "1.0.0";
      return $"{title} v{version}";
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
      return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    [HttpGet]
    public IActionResult Index()
    {
      return Ok(new
      {
        message = "Welcome to My First API",
        endpoints = new[] {
          "/api/user",
          "/home/info",
          "/home/health"
        }
      });
    }
  }
}
