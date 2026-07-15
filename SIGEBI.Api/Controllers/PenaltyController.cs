using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Penalties;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PenaltyController : ControllerBase
    {
        private readonly IPenaltyService _penaltyService;
        private readonly ILogger<PenaltyController> _logger;

        public PenaltyController(IPenaltyService penaltyService, ILogger<PenaltyController> logger)
        {
            _penaltyService = penaltyService;
            _logger = logger;
        }

        // GET: api/Penalty
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _penaltyService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching penalties: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/Penalty/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _penaltyService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching penalty {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/Penalty/User/{userId}
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var result = await _penaltyService.GetByUserIdAsync(userId);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching penalties for user {UserId}: {ErrorMessage}", userId, result.Message);
            return BadRequest(result);
        }

        // GET: api/Penalty/Active
        [HttpGet("Active")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _penaltyService.GetActiveAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching active penalties: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // POST: api/Penalty
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SavePenaltyDto savePenaltyDto)
        {
            var result = await _penaltyService.SaveAsync(savePenaltyDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // PUT: api/Penalty/Resolve
        [HttpPut("Resolve")]
        public async Task<IActionResult> Resolve([FromBody] UpdatePenaltyDto updatePenaltyDto)
        {
            var result = await _penaltyService.ResolveAsync(updatePenaltyDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // DELETE: api/Penalty/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _penaltyService.RemoveAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
