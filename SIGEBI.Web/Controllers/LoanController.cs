using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        // GET: Loan
        public async Task<IActionResult> Index()
        {
            var result = await _loanService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Solicitar(Guid userId, Guid bookId, DateTime dueDate)
        {
            var dto = new SIGEBI.Application.Dtos.Loans.SaveLoanDto
            {
                UserId = userId,
                BookId = bookId,
                DueDate = dueDate,
                CreatedBy = "Admin"
            };

            var result = await _loanService.SaveAsync(dto);

            var listResult = await _loanService.GetAllAsync();
            ViewBag.Exito = result.IsSuccess ? result.Message : null;
            ViewBag.Message = result.IsSuccess ? null : result.Message;

            return View("Index", listResult.Data);
        }
    }
}