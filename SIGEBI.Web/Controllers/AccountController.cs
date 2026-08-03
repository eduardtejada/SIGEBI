using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Users;
using SIGEBI.Web.Models;
using System.Security.Claims;

namespace SIGEBI.Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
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

            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            UserDto? user = null;

            try
            {
                var response = await client.GetAsync($"api/User/InstitutionalId/{institutionalId}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<UserDto>>(json);

                if (result == null || !result.IsSuccess || result.Data == null)
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "No se encontró ningún usuario con ese identificador."
                        : result.Message;
                    return View();
                }

                user = result.Data;
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al conectar con la API: {ex.Message}";
                return View();
            }

            if (user.Status != "Active")
            {
                ViewBag.Message = "Tu usuario no está activo. Contacta al administrador.";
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