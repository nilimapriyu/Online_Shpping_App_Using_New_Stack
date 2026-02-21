using Microsoft.AspNetCore.Identity;

namespace Online_Shpping_App_Using_New_Stack.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
