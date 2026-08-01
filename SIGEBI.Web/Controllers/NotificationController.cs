using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        
        public async Task<IActionResult> Index()
        {
            var result = await _notificationService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> MarcarLeida(Guid id)
        {
            var dto = new SIGEBI.Application.Dtos.Notifications.UpdateNotificationDto
            {
                Id = id,
                WasRead = true,
                UpdatedBy = "Admin"
            };

            await _notificationService.UpdateAsync(dto);

            return RedirectToAction("Index");
        }
    }
}