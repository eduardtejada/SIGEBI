using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Reports;
using SIGEBI.Web.Models;

namespace SIGEBI.Web.Controllers
{
    public class AuditLogController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuditLogController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
        {
            var from = desde ?? DateTime.UtcNow.AddMonths(-1);
            var to = hasta ?? DateTime.UtcNow;

            ViewBag.Desde = from.ToString("yyyy-MM-dd");
            ViewBag.Hasta = to.ToString("yyyy-MM-dd");

            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<AuditLogDto> auditLogs = new List<AuditLogDto>();

            try
            {
                var fromStr = from.ToString("yyyy-MM-ddTHH:mm:ss");
                var toStr = to.ToString("yyyy-MM-ddTHH:mm:ss");
                var response = await client.GetAsync($"api/AuditLog/DateRange?from={fromStr}&to={toStr}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<AuditLogDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                {
                    auditLogs = result.Data;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al obtener la bitácora de auditoría."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible actualmente.";
            }

            return View(auditLogs);
        }
    }
}