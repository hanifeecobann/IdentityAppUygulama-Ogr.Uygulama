using System.ComponentModel.DataAnnotations;

namespace IdentityAppUygulama.ViewModels
{
    public class LoginViewModel
    {
        [EmailAddress]
        public string Email { get; set; } = null!;
        [DataType(DataType.Password)]//Parola karakterleri görünmesin
        public string Password { get; set; } = null!;
        public bool RememberMe { get; set; } = true!;
    }
}
