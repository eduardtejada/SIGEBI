using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Users;
using SIGEBI.Web.Models;
using System.Text;

namespace SIGEBI.Web.Controllers
{
    public class UserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<UserDto> users = new List<UserDto>();

            try
            {
                var response = await client.GetAsync("api/User");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<UserDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                    users = result.Data;
                else
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message) ? "Error al obtener usuarios de la API." : result.Message;
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no est\u00e1 disponible actualmente.";
            }

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(string fullName, string institutionalId, string email, string type)
        {
            var dto = new SaveUserDto
            {
                FullName = fullName,
                InstitutionalId = institutionalId,
                Email = email,
                Type = type,
                CreatedBy = User.Identity?.Name ?? "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/User", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(responseJson);

                if (result != null && result.IsSuccess)
                {
                    TempData["Exito"] = "Usuario registrado correctamente.";
                    return RedirectToAction("Index");
                }
                ViewBag.Message = string.IsNullOrEmpty(result?.Message) ? "Error al registrar el usuario." : result.Message;
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no est\u00e1 disponible para registrar.";
            }

            List<UserDto> users = new List<UserDto>();
            try
            {
                var r2 = await client.GetAsync("api/User");
                var j2 = await r2.Content.ReadAsStringAsync();
                var res2 = JsonConvert.DeserializeObject<ApiResult<List<UserDto>>>(j2);
                if (res2 != null && res2.IsSuccess && res2.Data != null) users = res2.Data;
            }
            catch { }

            return View("Index", users);
        }

        // GET: /User/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var response = await client.GetAsync($"api/User/{id}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<UserDto>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                    return View(result.Data);

                TempData["Error"] = "No se encontr\u00f3 el usuario.";
            }
            catch (Exception)
            {
                TempData["Error"] = "El servicio de API no est\u00e1 disponible.";
            }

            return RedirectToAction("Index");
        }

        // POST: /User/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, string fullName, string email, string type, string status, string institutionalId = "")
        {
            var dto = new UpdateUserDto
            {
                Id = id,
                FullName = fullName,
                Email = email,
                Type = type,
                Status = status,
                UpdatedBy = User.Identity?.Name ?? "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync("api/User", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(responseJson);

                if (result != null && result.IsSuccess)
                {
                    TempData["Exito"] = "Usuario actualizado correctamente.";
                    return RedirectToAction("Index");
                }

                ViewBag.Message = string.IsNullOrEmpty(result?.Message) ? "Error al actualizar el usuario." : result.Message;
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no est\u00e1 disponible para actualizar.";
            }

            return View(new UserDto
            {
                Id = id,
                FullName = fullName,
                Email = email,
                Type = type,
                Status = status,
                InstitutionalId = institutionalId
            });
        }

        // POST: /User/Eliminar/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var response = await client.DeleteAsync($"api/User/{id}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(json);

                TempData[result != null && result.IsSuccess ? "Exito" : "Error"] =
                    result != null && result.IsSuccess
                        ? "Usuario eliminado correctamente."
                        : (string.IsNullOrEmpty(result?.Message) ? "Error al eliminar el usuario." : result.Message);
            }
            catch (Exception)
            {
                TempData["Error"] = "El servicio de API no est\u00e1 disponible para eliminar.";
            }

            return RedirectToAction("Index");
        }
    }
}