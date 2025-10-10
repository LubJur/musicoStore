using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Address : BaseEntity
{
    [MaxLength(255)] public string ZipCode { get; set; }
    [MaxLength(255)] public string Street { get; set; }
    [MaxLength(255)] public string City { get; set; }
    [MaxLength(255)] public string Country { get; set; }
    public int UserId { get; set; }
    public virtual User? User { get; set; }
}