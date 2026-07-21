using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

namespace Zoologico.MVC.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "El correo y la contraseña son obligatorios.");
                return View();
            }

            var result = Crud<Usuario>.ExecuteLogin(email, password);
            if (result == null || !result.Success || result.Data == null)
            {
                ModelState.AddModelError(string.Empty, result?.Message ?? "Credenciales inválidas.");
                return View();
            }

            var user = result.Data;

            // Define user claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.GivenName, $"{user.Nombres} {user.Apellidos}"),
                new Claim(ClaimTypes.Role, user.Rol?.NombreRol ?? "Invitado")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(4)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            // Dynamically set consumer static email
            CrudConfig.CurrentUserEmail = user.Email;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Logout
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            CrudConfig.CurrentUserEmail = string.Empty;
            return RedirectToAction("Login");
        }

        // POST: /Account/LoginInvitado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginInvitado()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, "invitado@bioutn.ec"),
                new Claim(ClaimTypes.GivenName, "Invitado"),
                new Claim(ClaimTypes.Role, "Invitado")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            CrudConfig.CurrentUserEmail = "invitado@bioutn.ec";

            return RedirectToAction("Index", "PlantasMadres");
        }

        // GET: /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
