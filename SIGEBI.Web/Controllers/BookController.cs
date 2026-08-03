using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Catalog;
using SIGEBI.Web.Models;
using System.Text;

namespace SIGEBI.Web.Controllers
{
    public class BookController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BookController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<BookDto> books = new List<BookDto>();

            try
            {
                var response = await client.GetAsync("api/Book");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<BookDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                    books = result.Data;
                else
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message) ? "Error al obtener libros de la API." : result.Message;
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no est\u00e1 disponible actualmente.";
            }

            return View(books);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(string isbn, string title, string author, string category, int totalCopies)
        {
            var dto = new SaveBookDto
            {
                ISBN = isbn,
                Title = title,
                Author = author,
                Category = category,
                TotalCopies = totalCopies,
                CreatedBy = User.Identity?.Name ?? "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Book", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(responseJson);

                if (result != null && result.IsSuccess)
                {
                    TempData["Exito"] = "Libro registrado correctamente.";
                    return RedirectToAction("Index");
                }
                ViewBag.Message = string.IsNullOrEmpty(result?.Message) ? "Error al registrar el libro." : result.Message;
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no est\u00e1 disponible para registrar.";
            }

            List<BookDto> books = new List<BookDto>();
            try
            {
                var r2 = await client.GetAsync("api/Book");
                var j2 = await r2.Content.ReadAsStringAsync();
                var res2 = JsonConvert.DeserializeObject<ApiResult<List<BookDto>>>(j2);
                if (res2 != null && res2.IsSuccess && res2.Data != null) books = res2.Data;
            }
            catch { }

            return View("Index", books);
        }

        // GET: /Book/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var response = await client.GetAsync($"api/Book/{id}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<BookDto>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                    return View(result.Data);

                TempData["Error"] = "No se encontr\u00f3 el libro.";
            }
            catch (Exception)
            {
                TempData["Error"] = "El servicio de API no est\u00e1 disponible.";
            }

            return RedirectToAction("Index");
        }

        // POST: /Book/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, string title, string author, string category, int totalCopies, string isbn = "")
        {
            var dto = new UpdateBookDto
            {
                Id = id,
                Title = title,
                Author = author,
                Category = category,
                TotalCopies = totalCopies,
                UpdatedBy = User.Identity?.Name ?? "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync("api/Book", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(responseJson);

                if (result != null && result.IsSuccess)
                {
                    TempData["Exito"] = "Libro actualizado correctamente.";
                    return RedirectToAction("Index");
                }

                ViewBag.Message = string.IsNullOrEmpty(result?.Message) ? "Error al actualizar el libro." : result.Message;
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no est\u00e1 disponible para actualizar.";
            }

            return View(new BookDto
            {
                Id = id,
                ISBN = isbn,
                Title = title,
                Author = author,
                Category = category,
                TotalCopies = totalCopies
            });
        }

        // POST: /Book/Eliminar/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var response = await client.DeleteAsync($"api/Book/{id}");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(json);

                TempData[result != null && result.IsSuccess ? "Exito" : "Error"] =
                    result != null && result.IsSuccess
                        ? "Libro eliminado correctamente."
                        : (string.IsNullOrEmpty(result?.Message) ? "Error al eliminar el libro." : result.Message);
            }
            catch (Exception)
            {
                TempData["Error"] = "El servicio de API no est\u00e1 disponible para eliminar.";
            }

            return RedirectToAction("Index");
        }
    }
}