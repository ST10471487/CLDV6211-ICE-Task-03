using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        [Range(0, 10000)]
        public decimal TotalAmount { get; set; }

        // Foreign Keys
        public int CustomerId { get; set; }
        public int FoodItemId { get; set; }

        // Navigation Properties
        public Customer? Customer { get; set; }
        public FoodItem? FoodItem { get; set; }
    }
}
