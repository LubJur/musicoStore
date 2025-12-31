using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Address : BaseEntity
{
    [MaxLength(255)] public required string? ZipCode { get; set; }
    [MaxLength(255)] public required string? Street { get; set; }
    [MaxLength(255)] public required string? City { get; set; }
    [MaxLength(255)] public required string? Country { get; set; }
    public int UserId { get; set; }
    public virtual User? User { get; set; }
}