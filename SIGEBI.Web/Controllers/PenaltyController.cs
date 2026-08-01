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

        [HttpPost]
        public async Task<IActionResult> Resolver(Guid id)
        {
            var dto = new SIGEBI.Application.Dtos.Penalties.UpdatePenaltyDto
            {
                Id = id,
                ResolutionReason = "Resuelta por el administrador.",
                UpdatedBy = "Admin"
            };

            await _penaltyService.ResolveAsync(dto);

            return RedirectToAction("Index");
        }
    }
}
     