using System.ComponentModel.DataAnnotations;

namespace Online_Shpping_App_Using_New_Stack.DTOs
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public int StockQuantity { get; set; }

        public IFormFile? ImageFile { get; set; }  // 👈 Add this
    }
}
