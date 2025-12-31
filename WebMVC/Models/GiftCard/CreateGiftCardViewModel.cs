using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.GiftCard;

public class CreateGiftCardViewModel
{
    [Required]
    [Display(Name = "Valid from")]
    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    [Required]
    [Display(Name = "Valid to")]
    public DateTime ValidTo { get; set; } = DateTime.UtcNow.AddDays(7);

    [Required]
    [Range(0, double.MaxValue)]
    [Display(Name = "Price reduction")]
    public decimal PriceReduction { get; set; }

    [Required]
    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;
}

