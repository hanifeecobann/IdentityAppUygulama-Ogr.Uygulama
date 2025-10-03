
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityAppUygulama.Models
{
    public class IdentityContext:IdentityDbContext<AppUser,AppRole,string>
    {
        //Dışarıdan conmnection string tanımlayacağımn için bu şekilde kullandım. benim vermiş olduğum özellikleri Dbcontext içerisine alarak kullanabilirim..
        public IdentityContext(DbContextOptions<IdentityContext> options):base(options)
        {
            
        }
    }
}
