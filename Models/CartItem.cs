using System.ComponentModel.DataAnnotations;

namespace Online_Shpping_App_Using_New_Stack.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product Product { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public string UserId { get; set; }
    }
}
