using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Notifications;
using SIGEBI.Web.Models;
using System.Text;

namespace SIGEBI.Web.Controllers
{
    public class NotificationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NotificationController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<NotificationDto> notifications = new List<NotificationDto>();

            try
            {
                var response = await client.GetAsync("api/Notification");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<NotificationDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                {
                    notifications = result.Data;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al obtener las notificaciones."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible actualmente.";
            }

            return View(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> MarcarLeida(Guid id)
        {
            var dto = new UpdateNotificationDto
            {
                Id = id,
                WasRead = true,
                UpdatedBy = "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await client.PutAsync("api/Notification", content);
            }
            catch (Exception)
            {
                TempData["Error"] = "El servicio de API no está disponible para actualizar notificaciones.";
            }

            return RedirectToAction("Index");
        }
    }
}