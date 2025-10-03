using IdentityAppUygulama.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAppUygulama
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddScoped<IEmailSender, MailKitEmailSender>(i =>
            new MailKitEmailSender(
                        builder.Configuration["EmailSender:Host"],
                        builder.Configuration.GetValue<int>("EmailSender:Port"),
                        builder.Configuration["EmailSender:UserName"],
                        builder.Configuration["EmailSender:Password"])
                                   );

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<IdentityContext>(options =>
            {
                var config = builder.Configuration.GetConnectionString("Default");
                options.UseSqlite(config);
            });
            builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<IdentityContext>().AddDefaultTokenProviders();
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 4;//en az dört karakter
                options.Password.RequireNonAlphanumeric = false;//alfanümerik karakter zorunluluðu yok
                options.Password.RequireLowercase = false;//küçük harf zorunluluðu yok
                options.Password.RequireUppercase = false;//büyük harf zorunluluðu yok
                options.Password.RequireDigit = false;//rakam zorunluluðu yok

                options.User.RequireUniqueEmail = true;//email benzersiz olmalý
                //options.User.AllowedUserNameCharacters= "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";//kullanýcý adýnda türkçe karakter olmasýn ve sadece bu karakterler olsun

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);//kullanýcý giriþi yanlýþ yaparsa hesabýný 5 dk kitledik.
                options.Lockout.MaxFailedAccessAttempts = 5; //kullanýcýya 5 yanlýþ girme hakký tanýdýk. %den fazla girerse hesabý 5 dk boyunca kilitlenecek.

                options.SignIn.RequireConfirmedEmail = true;//Hesaba giriþ yapabilmek için onaylý mail olmasý þartý


            });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";//rolüm olduðunda giriþ yaptýðýmda
                options.AccessDeniedPath = "/Account/AccessDenied";//rolüm olmadan uygulamaya giriþ yaptýðýmda eriþim yetkiniz yok uyarýsý verecektir.

                //Logout olmadýðý sürece 30 gün boyunca loginsiz giriþ yapýlýr.
                options.SlidingExpiration = true;//30n gün içinde girdikçe bu süre tekrar baþtan baþlar. 
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
            });



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();//Autentication için middleware ekledik.

            //Authentication (Kimlik Doðrulama) ? Kimsin? sorusunun cevabý.
            //Authorization(Yetkilendirme) ? Ne yapabilirsin? sorusunun cevabý.

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            IdentitySeedData.IdentityTestUser(app);//SeedDatadaki test verisini ekledik
            app.Run();
        }
    }
}
