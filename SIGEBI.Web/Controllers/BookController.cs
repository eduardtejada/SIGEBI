using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Web.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: Book
        public async Task<IActionResult> Index()
        {
            var result = await _bookService.GetAllAsync();

            if (!result.IsSuccess)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(string isbn, string title, string author, string category, int totalCopies)
        {
            var dto = new SIGEBI.Application.Dtos.Catalog.SaveBookDto
            {
                ISBN = isbn,
                Title = title,
                Author = author,
                Category = category,
                TotalCopies = totalCopies,
                CreatedBy = "Admin"
            };

            var result = await _bookService.SaveAsync(dto);

            var listResult = await _bookService.GetAllAsync();
            ViewBag.Exito = result.IsSuccess ? result.Message : null;
            ViewBag.Message = result.IsSuccess ? null : result.Message;

            return View("Index", listResult.Data);
        }
    }
}