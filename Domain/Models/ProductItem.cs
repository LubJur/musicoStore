using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class ProductItem : BaseEntity
{
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
    public int ProductId { get; set; }
    public virtual Product? Product { get; set; }
}