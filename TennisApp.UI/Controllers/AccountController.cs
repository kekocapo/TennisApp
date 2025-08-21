using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System;

namespace TennisApp.UI.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login(string returnUrl = "/")
        {
            var redirectUri = Url.Content(returnUrl);
            return Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, "Auth0");
        }

        public async Task<IActionResult> Logout()
        {
            // Capture the current URL including query string (if any)
            var currentUrl = HttpContext.Request.Path + HttpContext.Request.QueryString;

            // Sign out the user
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to the captured URL
            return Redirect("/");
        }
    }
}
