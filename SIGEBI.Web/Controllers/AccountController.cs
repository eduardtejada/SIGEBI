using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using System.Security.Claims;

namespace SIGEBI.Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string institutionalId)
        {
            if (string.IsNullOrWhiteSpace(institutionalId))
            {
                ViewBag.Message = "Debes ingresar tu identificador institucional.";
                return View();
            }

            var result = await _userService.GetByInstitutionalIdAsync(institutionalId);

            if (!result.IsSuccess || result.Data == null)
            {
                ViewBag.Message = "No se encontro ningun usuario con ese identificador.";
                return View();
            }

            var user = result.Data;

            if (user.Status != "Active")
            {
                ViewBag.Message = "Tu usuario no esta activo. Contacta al administrador.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("InstitutionalId", user.InstitutionalId),
                new Claim(ClaimTypes.Role, user.Type)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}