using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Models
{
    public class FoodItem
    {
        public int FoodItemId { get; set; }

        [Required(ErrorMessage = "Food name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 500)]
        public decimal Price { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }
    }
}
