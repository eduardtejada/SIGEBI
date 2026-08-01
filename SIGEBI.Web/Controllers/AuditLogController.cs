using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class AuditLogController : Controller
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

       
        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
        {
            var from = desde ?? DateTime.UtcNow.AddMonths(-1);
            var to = hasta ?? DateTime.UtcNow;

            var result = await _auditLogService.GetByDateRangeAsync(from, to);

            ViewBag.Desde = from.ToString("yyyy-MM-dd");
            ViewBag.Hasta = to.ToString("yyyy-MM-dd");

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }
    }
}