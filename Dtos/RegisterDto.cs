using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Dtos;

public class RegisterDto
{
  [Required]
  public required string UserName { get; set; }
  [Required]
  public required string Name { get; set; }
  [Required]
  [MinLength(8)]
  [MaxLength(64)]
  public required string Password { get; set; }
}