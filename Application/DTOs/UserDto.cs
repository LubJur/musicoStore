using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UserDto
{
    [StringLength(255)]
    public required string Email { get; set; }
    [StringLength(255)]
    public required string Name { get; set; }
    [StringLength(255)]
    public required string Surname { get; set; }
    public UserRole Role { get; set; }
}