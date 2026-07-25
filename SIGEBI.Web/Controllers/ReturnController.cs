using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class ReturnController : Controller
    {
        private readonly IReturnService _returnService;

        public ReturnController(IReturnService returnService)
        {
            _returnService = returnService;
        }

        // GET: Return
        public async Task<IActionResult> Index()
        {
            var result = await _returnService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }
    }
}
