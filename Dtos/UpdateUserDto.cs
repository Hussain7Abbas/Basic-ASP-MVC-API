using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Dtos;

public class UpdateUserDto
{
  [Required]
  public string? Name { get; set; }
  [Range(1, 120)]
  public int? Age { get; set; }
  [Range(0, 1)]
  public bool? IsStudent { get; set; }
}