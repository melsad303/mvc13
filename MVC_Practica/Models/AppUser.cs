using Microsoft.AspNetCore.Identity;

namespace MVC_Practica.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
