using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: User
        public async Task<IActionResult> Index()
        {
            var result = await _userService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(string fullName, string institutionalId, string email, string type)
        {
            var dto = new SIGEBI.Application.Dtos.Users.SaveUserDto
            {
                FullName = fullName,
                InstitutionalId = institutionalId,
                Email = email,
                Type = type,
                CreatedBy = "Admin"
            };

            var result = await _userService.SaveAsync(dto);

            var listResult = await _userService.GetAllAsync();
            ViewBag.Exito = result.IsSuccess ? result.Message : null;
            ViewBag.Message = result.IsSuccess ? null : result.Message;

            return View("Index", listResult.Data);
        }
    }
}