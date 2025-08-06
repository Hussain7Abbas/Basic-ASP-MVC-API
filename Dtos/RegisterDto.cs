using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Dtos;

public class RegisterDto
{
  [Required]
  [EmailAddress]
  public required string Email { get; set; }
  [Required]
  [MinLength(8)]
  [MaxLength(64)]
  public required string Password { get; set; }
}