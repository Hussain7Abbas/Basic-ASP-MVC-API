namespace MyFirstApi.Models;

public class UserPermission
{
  public int Id { get; set; }
  public string PermissionName { get; set; } = string.Empty;

  public string UserId { get; set; } = string.Empty;
  public AppUser User { get; set; } = default!;
}
