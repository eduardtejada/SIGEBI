using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using System.Linq;

namespace SIGEBI.Web.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;
        private readonly IUserService _userService;
        private readonly IBookService _bookService;

        public LoanController(ILoanService loanService, IUserService userService, IBookService bookService)
        {
            _loanService = loanService;
            _userService = userService;
            _bookService = bookService;
        }

        // GET: Loan
        public async Task<IActionResult> Index()
        {
            var result = await _loanService.GetAllAsync();

            await CargarListasParaFormulario();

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

            await CargarListasParaFormulario();

            return View("Index", listResult.Data);
        }

        private async Task CargarListasParaFormulario()
        {
            var usuariosResult = await _userService.GetAllAsync();
            var librosResult = await _bookService.GetAllAsync();

            var usuarios = usuariosResult.IsSuccess ? usuariosResult.Data : null;
            var libros = librosResult.IsSuccess ? librosResult.Data : null;

            ViewBag.Usuarios = usuarios;
            ViewBag.Libros = libros;

            ViewBag.NombresUsuarios = usuarios != null
                ? usuarios.ToDictionary(u => u.Id, u => u.FullName + " (" + u.InstitutionalId + ")")
                : new Dictionary<Guid, string>();

            ViewBag.TitulosLibros = libros != null
                ? libros.ToDictionary(b => b.Id, b => b.Title)
                : new Dictionary<Guid, string>();
        }
    }
}