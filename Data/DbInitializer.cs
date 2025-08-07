using Microsoft.AspNetCore.Identity;
using MyFirstApi.Models;

namespace MyFirstApi.Data;

public class DbInitializer
{
  public static async Task SeedRootUser(UserManager<AppUser> userManager, AppDbContext dbContext)
  {
    // check if root user already exists
    if (await userManager.FindByNameAsync("root") != null)
    {
      return;
    }

    // Create root user
    var rootUser = new AppUser { UserName = "root", Name = "Root", Age = 18, IsStudent = false };
    var result = await userManager.CreateAsync(rootUser, "Root123!");

    if (!result.Succeeded)
    {
      throw new Exception($"Failed to create root user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
    }

    // Add all permissions to root user
    var permissions = new[] { AppPermissions.CanCreateUser, AppPermissions.CanUpdateUser, AppPermissions.CanDeleteUser, AppPermissions.CanViewUser };

    foreach (var permission in permissions)
    {
      var userPermission = new UserPermission
      {
        UserId = rootUser.Id,
        PermissionName = permission
      };
      dbContext.UserPermissions.Add(userPermission);
    }

    await dbContext.SaveChangesAsync();
  }
}
