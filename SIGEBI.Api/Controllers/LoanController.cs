using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Loans;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;
        private readonly ILogger<LoanController> _logger;

        public LoanController(ILoanService loanService, ILogger<LoanController> logger)
        {
            _loanService = loanService;
            _logger = logger;
        }

        // GET: api/Loan
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _loanService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching loans: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/Loan/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _loanService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching loan {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/Loan/User/{userId}
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var result = await _loanService.GetByUserIdAsync(userId);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching loans for user {UserId}: {ErrorMessage}", userId, result.Message);
            return BadRequest(result);
        }

        // GET: api/Loan/Overdue
        [HttpGet("Overdue")]
        public async Task<IActionResult> GetOverdue()
        {
            var result = await _loanService.GetOverdueAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching overdue loans: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // POST: api/Loan
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaveLoanDto saveLoanDto)
        {
            var result = await _loanService.SaveAsync(saveLoanDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // PUT: api/Loan
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateLoanDto updateLoanDto)
        {
            var result = await _loanService.UpdateAsync(updateLoanDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // DELETE: api/Loan/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _loanService.RemoveAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
