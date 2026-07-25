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

        // GET: AuditLog
        public async Task<IActionResult> Index()
        {
            var result = await _auditLogService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }
    }
}
