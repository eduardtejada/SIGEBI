using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Catalog;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BookController> _logger;

        public BookController(IBookService bookService, ILogger<BookController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        // GET: api/Book
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _bookService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching books: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/Book/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _bookService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching book {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/Book/Available
        [HttpGet("Available")]
        public async Task<IActionResult> GetAvailable()
        {
            var result = await _bookService.GetAvailableAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching available books: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/Book/Isbn/{isbn}
        [HttpGet("Isbn/{isbn}")]
        public async Task<IActionResult> GetByIsbn(string isbn)
        {
            var result = await _bookService.GetByIsbnAsync(isbn);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching book by ISBN {Isbn}: {ErrorMessage}", isbn, result.Message);
            return NotFound(result);
        }

        // POST: api/Book
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaveBookDto saveBookDto)
        {
            var result = await _bookService.SaveAsync(saveBookDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // PUT: api/Book
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateBookDto updateBookDto)
        {
            var result = await _bookService.UpdateAsync(updateBookDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // DELETE: api/Book/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _bookService.RemoveAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
