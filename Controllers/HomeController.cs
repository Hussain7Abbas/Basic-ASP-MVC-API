using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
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
      string title = _config["AppSettings:Title"] ?? "No Title";
      string version = _config["AppSettings:Version"] ?? "No Version";
      return $"{title} v{version}";
    }
  }
}
