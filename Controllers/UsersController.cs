using IdentityAppUygulama.Models;
using IdentityAppUygulama.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityAppUygulama.Controllers
{
    [Authorize(Roles ="admin,customer")]//Sadece admin ve customerlar giriş yapabilir.
    public class UsersController : Controller
    {
        private UserManager<AppUser> _userManager;
        private RoleManager<AppRole> _roleManager;
        public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        //[AllowAnonymous]//Kimliği olmayanların erişimine sadece burayı açmak istersem
        public IActionResult Index()
        {
            return View(_userManager.Users);
        }

       
        public async Task<IActionResult> Edit(string id)
        {
            if(id== null)
            {
                return RedirectToAction("Index");
            }
            var user= await _userManager.FindByIdAsync(id);
            if(user!=null)
            {
                ViewBag.Roles= await _roleManager.Roles.Select(i=>i.Name).ToListAsync();//Bütün rolleri listelettik ve viewbagle taşıdık
                return View(new EditViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Email = user.Email,
                    SelectedRoles= await _userManager.GetRolesAsync(user) //Kullanıcının varolan rollerden birini seçebileceği alanı da burada oluşturuyoruz

                });
            }
            return RedirectToAction("Index");

        }
        [HttpPost]
        public async Task<IActionResult> Edit(string id,EditViewModel model)
        {
            if(id!=model.Id)
            {
                return RedirectToAction("Index");
            }
            if(ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);//kullanıcıyı veritabanından seçtim
                if( user!=null )
                {
                    user.UserName= model.UserName;
                    user.Email = model.Email;
                    user.FullName = model.FullName;

                    var result=await _userManager.UpdateAsync(user);
                    if (result.Succeeded && !string.IsNullOrEmpty(model.Password))
                    {
                       await _userManager.RemovePasswordAsync(user);
                       await _userManager.AddPasswordAsync(user, model.Password);
                    }
                    if(result.Succeeded)
                    {
                         await _userManager.RemoveFromRolesAsync(user,await _userManager.GetRolesAsync(user));//kullanıcının rollerini kullanıcıdan sildim.
                        if (model.SelectedRoles != null)
                        {
                            await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                        }
                        return RedirectToAction("Index");
                    }
                    foreach (IdentityError err in result.Errors)
                    {
                        ModelState.AddModelError("", err.Description);
                    }
                }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user=await _userManager.FindByIdAsync(id);
            if (user!=null)
            {
               await _userManager.DeleteAsync(user);
            }
            return RedirectToAction("Index");
        }
    }
}
