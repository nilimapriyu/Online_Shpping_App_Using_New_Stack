using System.ComponentModel.DataAnnotations;

namespace Online_Shpping_App_Using_New_Stack.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
