using Microsoft.AspNetCore.Http.HttpResults;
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
       
        [HttpPost]
        public async Task<IActionResult> Registrar(Guid loanId, Guid processedByUserId)
        {
            var dto = new SIGEBI.Application.Dtos.Returns.SaveReturnDto
            {
                LoanId = loanId,
                ProcessedByUserId = processedByUserId,
                CreatedBy = "Admin"
            };

            var result = await _returnService.SaveAsync(dto);

            var listResult = await _returnService.GetAllAsync();
            ViewBag.Exito = result.IsSuccess ? result.Message : null;
            ViewBag.Message = result.IsSuccess ? null : result.Message;

            return View("Index", listResult.Data);
        }
    }
}

