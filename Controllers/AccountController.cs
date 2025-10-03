using IdentityAppUygulama.Models;
using IdentityAppUygulama.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Encodings.Web;

namespace IdentityAppUygulama.Controllers
{
    public class AccountController : Controller
    {
        private UserManager<AppUser> _userManager;
        private RoleManager<AppRole> _roleManager;
        private SignInManager<AppUser> _signInManager;
        private IEmailSender _emailSender;
        public AccountController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, SignInManager<AppUser> signInManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            //bilgilerimiz doğru girilmişse
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    await _signInManager.SignOutAsync();//Kullanıcı daha önce giriş yaptıysa cookiesi sıfırlansın

                    //Kullanıcı email'i onaylı değilse
                    if (!await _userManager.IsEmailConfirmedAsync(user))
                    {
                        ModelState.AddModelError("", "Hesabınızı onaylayınız");
                        return View(model);
                    }
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);//true özelliği ile 5 yanlış giriş hakkını da aktif ettik.

                    if ((result.Succeeded))
                    {
                        await _userManager.ResetAccessFailedCountAsync(user);//Hatalı girme sayacını sıfırladık.
                        await _userManager.SetLockoutEndDateAsync(user, null);//kilitlenme süresini sınırsıza çektik

                        return RedirectToAction("Index", "Home");
                    }
                    else if (result.IsLockedOut)//kullanıcının 5 girşi de yanlışsa
                    {
                        var lockoutDate = await _userManager.GetLockoutEndDateAsync(user);
                        var timeLeft = lockoutDate.Value - DateTime.Now;//ne kadar süresi var?
                        ModelState.AddModelError("", $"Hesabınız kilitlenmiştir.Lütfen {timeLeft.Minutes} dakika sonra tekrar deneyiniz ");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Parolanız hatalı");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Bu mail ile eşleşen bir hesap bulunamamıştır");
                }
            }
            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    FullName = model.UserName

                };
                IdentityResult res = await _userManager.CreateAsync(user, model.Password);//her eklediğim kullanıcı uygulamaya giriş yapmasın dediğim zaman password bilgisini de eklemem gerekiyor burada. 

                if (res.Succeeded) //res başarılı ise
                {
                    //ilgili kullanıcı için token üret
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    //bu kısımda confirmEmail metoduna yönlendiriyoruz.Peki bu metot nerde accountta.
                    var url = Url.Action("ConfirmEmail", "Account", new { Id = user.Id, token = token });
                    //url bilgisi de email ile gönderiliyor olacak

                    //Email Gönderim
                    await _emailSender.SendEmailAsync(user.Email, "Hesap Onayı", $"Lütfen email hesabınızı onaylamak için linke <a href='https://localhost:7141{url}'>tıklayınız.</a>");


                    TempData["message"] = "Email hesabınızdaki onay mailini tıklayınız";
                    return RedirectToAction("Login", "Account");
                }
                foreach (IdentityError eror in res.Errors)
                {
                    ModelState.AddModelError("", eror.Description);//hata mesajlarını modelstate'e ekliyoruz
                }


            }
            return View(model);
        }

        public async Task<IActionResult> ConfirmEmail(string Id, string token)
        {
            if (Id == null || token == null)
            {
                TempData["message"] = "Geçersiz Token Bilgisi";
                return View();
            }
            var user = await _userManager.FindByIdAsync(Id);
            if (user != null)
            {
                var result = await _userManager.ConfirmEmailAsync(user, token);

                if ((result.Succeeded))
                {
                    TempData["message"] = "Hesabınız onaylandı";
                    return RedirectToAction("Login", "Account");
                }
            }
            TempData["message"] = "Kullanıcı Bulunamadı";
            return View();
        }


        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["message"] = "E-posta adresinizi giriniz.";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                TempData["message"] = "Bu e-posta adresiyle kayıtlı kullanıcı bulunamadı.";
                return View();
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Token'ı güvenli şekilde encode ediyoruz
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var callbackUrl = Url.Action(
                "ResetPassword",
                "Account",
                new { userId = user.Id, token = encodedToken },
                protocol: Request.Scheme);

            // Burada MailKit ya da başka bir e-posta servisi ile mail gönder
            await _emailSender.SendEmailAsync(email, "Parola Sıfırlama",
                $"Parolanızı sıfırlamak için <a href='{callbackUrl}'>buraya tıklayın</a>");

            TempData["message"] = "Parola sıfırlama bağlantısı e-postanıza gönderildi.";
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            if (userId == null || token == null)
            {
                TempData["message"] = "Geçersiz şifre sıfırlama linki.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordModel
            {
                UserId = userId,
                Token = token
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                TempData["message"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Login");
            }

            // Token decode ediliyor
            var decodedBytes = WebEncoders.Base64UrlDecode(model.Token);
            var normalToken = Encoding.UTF8.GetString(decodedBytes);

            var result = await _userManager.ResetPasswordAsync(user, normalToken, model.Password);

            if (result.Succeeded)
            {
                TempData["message"] = "Şifreniz başarıyla güncellendi.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
    }
}
