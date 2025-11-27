using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    public class LanguagController : Controller
    {

        [HttpGet]

        public IActionResult SetLanguag(string culter,string Retenurl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culter)),
                new CookieOptions { Expires=DateTimeOffset.UtcNow.AddYears(1)}
         
                );

            return LocalRedirect(Retenurl);
        }

    }
}
