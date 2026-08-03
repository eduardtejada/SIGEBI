using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Penalties;
using SIGEBI.Application.Dtos.Users;
using SIGEBI.Web.Models;
using System.Text;

namespace SIGEBI.Web.Controllers
{
    public class PenaltyController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PenaltyController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<PenaltyDto> penalties = new List<PenaltyDto>();

            try
            {
                var response = await client.GetAsync("api/Penalty");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<PenaltyDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                {
                    penalties = result.Data;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al obtener las penalizaciones."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible actualmente.";
            }

            await CargarNombresUsuarios(client);

            return View(penalties);
        }

        [HttpPost]
        public async Task<IActionResult> Resolver(Guid id)
        {
            var dto = new UpdatePenaltyDto
            {
                Id = id,
                ResolutionReason = "Resuelta por el administrador.",
                UpdatedBy = "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await client.PutAsync("api/Penalty/Resolve", content);
            }
            catch (Exception)
            {
                TempData["Error"] = "El servicio de API no está disponible para resolver penalizaciones.";
            }

            return RedirectToAction("Index");
        }

        private async Task CargarNombresUsuarios(HttpClient client)
        {
            List<UserDto>? usuarios = null;

            try
            {
                var response = await client.GetAsync("api/User");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<UserDto>>>(json);
                if (result != null && result.IsSuccess)
                    usuarios = result.Data;
            }
            catch { }

            ViewBag.NombresUsuarios = usuarios != null
                ? usuarios.ToDictionary(u => u.Id, u => u.FullName + " (" + u.InstitutionalId + ")")
                : new Dictionary<Guid, string>();
        }
    }
}