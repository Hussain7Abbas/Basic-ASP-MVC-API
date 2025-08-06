using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Dtos;

public class CreateAppUserDto
{
  [Required]
  public required string Name { get; set; }
  [Range(1, 120)]
  public int Age { get; set; }
  [Required]
  [Range(0, 1)]
  public bool IsStudent { get; set; }
}