using System.ComponentModel.DataAnnotations;

namespace Online_Shpping_App_Using_New_Stack.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        public int StockQuantity { get; set; }

        public int? CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
