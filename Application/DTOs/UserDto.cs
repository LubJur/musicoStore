using System.ComponentModel.DataAnnotations;
using Domain.Models;

namespace Application.DTOs;

public class UserDto : BaseDto
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public UserRole Role { get; set; }
}