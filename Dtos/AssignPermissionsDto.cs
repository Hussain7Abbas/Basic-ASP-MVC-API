using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Dtos;

public class AssignPermissionsDto
{
  [Required]
  public required string[] Permissions { get; set; }
}