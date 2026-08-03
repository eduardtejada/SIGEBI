using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Catalog;
using SIGEBI.Application.Dtos.Loans;
using SIGEBI.Application.Dtos.Users;
using SIGEBI.Web.Models;
using System.Text;

namespace SIGEBI.Web.Controllers
{
    public class LoanController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoanController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<LoanDto> loans = new List<LoanDto>();

            try
            {
                var response = await client.GetAsync("api/Loan");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<LoanDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                {
                    loans = result.Data;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al obtener los préstamos."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible actualmente.";
            }

            await CargarListasParaFormulario(client);

            return View(loans);
        }

        [HttpPost]
        public async Task<IActionResult> Solicitar(Guid userId, Guid bookId, DateTime dueDate)
        {
            var dto = new SaveLoanDto
            {
                UserId = userId,
                BookId = bookId,
                DueDate = dueDate,
                CreatedBy = "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Loan", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(responseJson);

                if (result != null && result.IsSuccess)
                {
                    ViewBag.Exito = result.Message;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al solicitar el préstamo."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible para registrar solicitudes.";
            }

            List<LoanDto> loans = new List<LoanDto>();
            try
            {
                var response = await client.GetAsync("api/Loan");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<LoanDto>>>(json);
                if (result != null && result.IsSuccess && result.Data != null)
                    loans = result.Data;
            }
            catch { }

            await CargarListasParaFormulario(client);

            return View("Index", loans);
        }

        private async Task CargarListasParaFormulario(HttpClient client)
        {
            List<UserDto>? usuarios = null;
            List<BookDto>? libros = null;

            try
            {
                var responseUsers = await client.GetAsync("api/User");
                var jsonUsers = await responseUsers.Content.ReadAsStringAsync();
                var resultUsers = JsonConvert.DeserializeObject<ApiResult<List<UserDto>>>(jsonUsers);
                if (resultUsers != null && resultUsers.IsSuccess)
                    usuarios = resultUsers.Data;

                var responseBooks = await client.GetAsync("api/Book");
                var jsonBooks = await responseBooks.Content.ReadAsStringAsync();
                var resultBooks = JsonConvert.DeserializeObject<ApiResult<List<BookDto>>>(jsonBooks);
                if (resultBooks != null && resultBooks.IsSuccess)
                    libros = resultBooks.Data;
            }
            catch { }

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