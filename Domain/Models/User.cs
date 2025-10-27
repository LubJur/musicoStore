using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class User : BaseEntity
{
    [MaxLength(255)] public required string Email { get; set; }

    [MaxLength(255)] public required string Name { get; set; }

    [MaxLength(255)] public required string Surname { get; set; }

    public UserRole Role { get; set; }
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual Cart? Cart { get; set; }
    public virtual Address? Address { get; set; }
}