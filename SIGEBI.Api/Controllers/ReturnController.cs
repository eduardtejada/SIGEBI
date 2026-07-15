using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Returns;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnController : ControllerBase
    {
        private readonly IReturnService _returnService;
        private readonly ILogger<ReturnController> _logger;

        public ReturnController(IReturnService returnService, ILogger<ReturnController> logger)
        {
            _returnService = returnService;
            _logger = logger;
        }

        // GET: api/Return
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _returnService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching returns: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/Return/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _returnService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching return {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/Return/Late
        [HttpGet("Late")]
        public async Task<IActionResult> GetLateReturns()
        {
            var result = await _returnService.GetLateReturnsAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching late returns: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // POST: api/Return
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaveReturnDto saveReturnDto)
        {
            var result = await _returnService.SaveAsync(saveReturnDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // PUT: api/Return
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateReturnDto updateReturnDto)
        {
            var result = await _returnService.UpdateAsync(updateReturnDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // DELETE: api/Return/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _returnService.RemoveAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
