using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace MyFirstApi.Models;

public class AppUser : IdentityUser
{
    public required string Name { get; set; }
    public int? Age { get; set; }
    public bool? IsStudent { get; set; }
    [JsonIgnore]
    public ICollection<UserPermission> Permissions { get; set; } = new List<UserPermission>();

}
