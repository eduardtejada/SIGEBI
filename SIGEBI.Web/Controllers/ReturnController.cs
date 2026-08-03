using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SIGEBI.Application.Dtos.Catalog;
using SIGEBI.Application.Dtos.Loans;
using SIGEBI.Application.Dtos.Returns;
using SIGEBI.Application.Dtos.Users;
using SIGEBI.Web.Models;
using System.Text;

namespace SIGEBI.Web.Controllers
{
    public class ReturnController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ReturnController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SIGEBIApi");
            List<ReturnDto> returns = new List<ReturnDto>();

            try
            {
                var response = await client.GetAsync("api/Return");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<ReturnDto>>>(json);

                if (result != null && result.IsSuccess && result.Data != null)
                {
                    returns = result.Data;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al obtener las devoluciones."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible actualmente.";
            }

            await CargarListasParaFormulario(client);

            return View(returns);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(Guid loanId, Guid processedByUserId)
        {
            var dto = new SaveReturnDto
            {
                LoanId = loanId,
                ProcessedByUserId = processedByUserId,
                CreatedBy = "Admin"
            };

            var client = _httpClientFactory.CreateClient("SIGEBIApi");

            try
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Return", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult>(responseJson);

                if (result != null && result.IsSuccess)
                {
                    ViewBag.Exito = result.Message;
                }
                else
                {
                    ViewBag.Message = string.IsNullOrEmpty(result?.Message)
                        ? "Error al registrar la devolución."
                        : result.Message;
                }
            }
            catch (Exception)
            {
                ViewBag.Message = "El servicio de API no está disponible para registrar devoluciones.";
            }

            List<ReturnDto> returns = new List<ReturnDto>();
            try
            {
                var response = await client.GetAsync("api/Return");
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResult<List<ReturnDto>>>(json);
                if (result != null && result.IsSuccess && result.Data != null)
                    returns = result.Data;
            }
            catch { }

            await CargarListasParaFormulario(client);

            return View("Index", returns);
        }

        private async Task CargarListasParaFormulario(HttpClient client)
        {
            List<LoanDto>? prestamos = null;
            List<UserDto>? usuarios = null;
            List<BookDto>? libros = null;

            try
            {
                var responseLoans = await client.GetAsync("api/Loan");
                var jsonLoans = await responseLoans.Content.ReadAsStringAsync();
                var resultLoans = JsonConvert.DeserializeObject<ApiResult<List<LoanDto>>>(jsonLoans);
                if (resultLoans != null && resultLoans.IsSuccess)
                    prestamos = resultLoans.Data;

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

            var etiquetasPrestamos = new Dictionary<Guid, string>();
            var prestamosPendientes = new List<object>();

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