using Microsoft.AspNetCore.Identity;

namespace IdentityAppUygulama.Models
{
    public class AppUser:IdentityUser//User ile ilgili ekstra özellikler eklemek istersek bu sınıfı kullanırız
    {
        public string? FullName { get; set; }

    }
}
