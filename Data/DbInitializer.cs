using Microsoft.AspNetCore.Identity;

namespace MyFirstApi.Data;

public class DbInitializer
{
  public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
  {
    string[] roleNames = ["admin", "student", "teacher"];

    foreach (var role in roleNames)
    {
      if (!await roleManager.RoleExistsAsync(role))
        await roleManager.CreateAsync(new IdentityRole(role));
    }
  }
}
