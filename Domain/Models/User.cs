using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public enum UserRole
{
    User,
    Admin
}

public class User : BaseEntity
{
    [MaxLength(255)]
    public string Email { get; set; }
    
    [MaxLength(255)]
    public string Name { get; set; }
    
    [MaxLength(255)]
    public string Surname { get; set; }
    
    public UserRole Role { get; set; }
    
}