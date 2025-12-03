using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.User;

public class UserCreateUpdateDto
{
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public required string Email { get; set; }
    [StringLength(255)]
    public required string Name { get; set; }
    [StringLength(255)]
    public required string Surname { get; set; }
    [Required]
    public UserRole Role { get; set; }
}