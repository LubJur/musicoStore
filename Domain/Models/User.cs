using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class User : BaseEntity
{
    [MaxLength(450)]
    public required string IdentityId { get; set; }

    [MaxLength(255)] public required string Email { get; set; }

    [MaxLength(255)] public required string Name { get; set; }

    [MaxLength(255)] public required string Surname { get; set; }

    public UserRole Role { get; set; }
    public virtual ICollection<Order> Orders { get; set; } = [];
    public virtual ICollection<GiftCard> GiftCards { get; set; } = [];
    public virtual Cart? Cart { get; set; }
    public virtual Address? Address { get; set; }
}