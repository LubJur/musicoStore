using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Category
{
    public class CategoryBaseDto
    {
        [StringLength(255)]
        public required string Name { get; set; }
    }
}
