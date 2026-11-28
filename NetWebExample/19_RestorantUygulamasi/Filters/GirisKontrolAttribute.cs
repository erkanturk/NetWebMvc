using _19_RestorantUygulamasi.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace _19_RestorantUygulamasi.Filters
{
    public class GirisKontrolAttribute:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var kullaniciAdi = context.HttpContext.Session.GetString(SessionKeys.KullaniciAdi);
            if (string.IsNullOrEmpty(kullaniciAdi))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
        
    }
}
