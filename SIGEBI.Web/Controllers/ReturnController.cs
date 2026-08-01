using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using System.Linq;

namespace SIGEBI.Web.Controllers
{
    public class ReturnController : Controller
    {
        private readonly IReturnService _returnService;
        private readonly ILoanService _loanService;
        private readonly IUserService _userService;
        private readonly IBookService _bookService;

        public ReturnController(IReturnService returnService, ILoanService loanService, IUserService userService, IBookService bookService)
        {
            _returnService = returnService;
            _loanService = loanService;
            _userService = userService;
            _bookService = bookService;
        }

        // GET: Return
        public async Task<IActionResult> Index()
        {
            var result = await _returnService.GetAllAsync();

            await CargarListasParaFormulario();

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

            await CargarListasParaFormulario();

            return View("Index", listResult.Data);
        }

        private async Task CargarListasParaFormulario()
        {
            var prestamosResult = await _loanService.GetAllAsync();
            var usuariosResult = await _userService.GetAllAsync();
            var librosResult = await _bookService.GetAllAsync();

            var prestamos = prestamosResult.IsSuccess ? prestamosResult.Data : null;
            var usuarios = usuariosResult.IsSuccess ? usuariosResult.Data : null;
            var libros = librosResult.IsSuccess ? librosResult.Data : null;

            var prestamosPendientes = new List<dynamic>();
            var etiquetasPrestamos = new Dictionary<Guid, string>();

            if (prestamos != null && usuarios != null && libros != null)
            {
                foreach (var prestamo in prestamos)
                {
                    var usuario = usuarios.FirstOrDefault(u => u.Id == prestamo.UserId);
                    var libro = libros.FirstOrDefault(b => b.Id == prestamo.BookId);

                    var etiqueta = (libro != null ? libro.Title : "Libro desconocido") + " - " +
                                   (usuario != null ? usuario.FullName + " (" + usuario.InstitutionalId + ")" : "Usuario desconocido");

                    etiquetasPrestamos[prestamo.Id] = etiqueta;

                    if (prestamo.Status != "Returned")
                    {
                        prestamosPendientes.Add(new { Id = prestamo.Id, Label = etiqueta });
                    }
                }
            }

            ViewBag.PrestamosPendientes = prestamosPendientes;
            ViewBag.EtiquetasPrestamos = etiquetasPrestamos;
            ViewBag.Usuarios = usuarios;
        }
    }
}