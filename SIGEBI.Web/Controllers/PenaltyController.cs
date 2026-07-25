using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class PenaltyController : Controller
    {
        private readonly IPenaltyService _penaltyService;

        public PenaltyController(IPenaltyService penaltyService)
        {
            _penaltyService = penaltyService;
        }

        // GET: Penalty
        public async Task<IActionResult> Index()
        {
            var result = await _penaltyService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }
    }
}
