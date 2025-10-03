using IdentityAppUygulama.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace IdentityAppUygulama.TagHelpers
{
    [HtmlTargetElement("td",Attributes="asp-role-users")]//taghelper'ın çalışacağı yerlerin kapsamı veriliyor.Atributte kısmında bağlantısının hangi isimde olduğunu belirtiyourz
    public class RoleUsersTagHelper:TagHelper
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        public RoleUsersTagHelper(RoleManager<AppRole> roleManager,UserManager<AppUser> userManager)
        {
           _roleManager = roleManager;
            _userManager = userManager;
        }
        [HtmlAttributeName("asp-role-users")]//taghelper için roleIdde kullanılacak kısmı burada da propertye atributte atadık.
        public string? RoleId { get; set; } = null!;

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var userNames=new List<string>();
            var role=await _roleManager.FindByIdAsync(RoleId);

            if(role!=null && role.Name !=null)//rolü ve name'i null değilse
            {
                foreach (var user in _userManager.Users)
                {
                    //kullanıcıların içinde role name'i ile eşleşenleri döndür
                    if(await _userManager.IsInRoleAsync(user,role.Name))
                    {
                        userNames.Add(user.UserName ?? "");//Eğer nullsa boş bir string değer
                    }
                }
                output.Content.SetHtmlContent(userNames.Count==0 ? "Kullanıcı yok": setHtml(userNames));
                //Dışarıya çıktıyı html olarak veriyoruz eger kullanıcı varsa sethtmlkısmından veriler gelecek ve aşağıda belirtmiş olduğum kurallara uygun gösterilecektir.
            }
        }


        private string setHtml(List<string> userNames)
        {
            var html = "<ul>";//listeyi açtık
            foreach (var user in userNames)//her bir user listede bir yer tutacak,listelenecek
            {
                html += "<li>"+ user +"</li>";//yazım şekli de bu şekilde

            }
            html += "</ul>";//listeyi kapattık

            return html;
        }
    }
}
