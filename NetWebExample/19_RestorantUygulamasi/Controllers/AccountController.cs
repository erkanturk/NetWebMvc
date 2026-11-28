using _19_RestorantUygulamasi.DataContext;
using _19_RestorantUygulamasi.Helpers;
using _19_RestorantUygulamasi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _19_RestorantUygulamasi.Controllers
{
    public class AccountController(RestorantContext context) : Controller
    {
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString(SessionKeys.KullaniciAdi) is not null)
            {
                return RedirectToAction("Index", "Garson");
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Kullanici model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var kullanici = await context.Kullanicilar
                .FirstOrDefaultAsync(k=>k.KullaniciAdi==model.KullaniciAdi&&k.Sifre==model.Sifre);
            if (kullanici is null)
            {
                ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı";
                return View(model);
            }
            HttpContext.Session.SetString(SessionKeys.KullaniciAdi, kullanici.KullaniciAdi);
            HttpContext.Session.SetString(SessionKeys.Rol, kullanici.Rol);
            return RedirectToAction("Index", "Garson");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
