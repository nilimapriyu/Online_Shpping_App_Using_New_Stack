using System.ComponentModel.DataAnnotations;

namespace Online_Shpping_App_Using_New_Stack.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
