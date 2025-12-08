using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Account
{
    public class UserProfileViewModel
    {
        public string? Email { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Surname { get; set; } = string.Empty;

        [Display(Name = "Street Address")]
        public string? Street { get; set; }

        public string? City { get; set; }

        [Display(Name = "Zip / Postal Code")]
        public string? ZipCode { get; set; }

        public string? Country { get; set; }
    }
}
