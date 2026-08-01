using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using System.Linq;

namespace SIGEBI.Web.Controllers
{
    public class PenaltyController : Controller
    {
        private readonly IPenaltyService _penaltyService;
        private readonly IUserService _userService;

        public PenaltyController(IPenaltyService penaltyService, IUserService userService)
        {
            _penaltyService = penaltyService;
            _userService = userService;
        }

        // GET: Penalty
        public async Task<IActionResult> Index()
        {
            var result = await _penaltyService.GetAllAsync();

            await CargarNombresUsuarios();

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

        private async Task CargarNombresUsuarios()
        {
            var usuariosResult = await _userService.GetAllAsync();
            var usuarios = usuariosResult.IsSuccess ? usuariosResult.Data : null;

            ViewBag.NombresUsuarios = usuarios != null
                ? usuarios.ToDictionary(u => u.Id, u => u.FullName + " (" + u.InstitutionalId + ")")
                : new Dictionary<Guid, string>();
        }
    }
}