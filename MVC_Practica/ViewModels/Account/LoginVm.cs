using System.ComponentModel.DataAnnotations;

namespace MVC_Practica.ViewModels.Account
{
    public class LoginVm
    {
        [Required]
        public string UsernameOrEmail { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
