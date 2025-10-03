using System.ComponentModel.DataAnnotations;

namespace IdentityAppUygulama.ViewModels
{
    public class ResetPasswordModel
    {

        public string UserId { get; set; } = "";
        [Required]
        
        public string Token { get; set; }=string.Empty;

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }=string.Empty;
        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Girmiş olduğunuz parolalar eşleşmiyor")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
