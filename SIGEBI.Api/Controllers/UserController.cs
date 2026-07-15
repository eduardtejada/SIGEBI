using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Users;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // GET: api/User
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _userService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching users: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/User/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _userService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching user {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/User/InstitutionalId/{institutionalId}
        [HttpGet("InstitutionalId/{institutionalId}")]
        public async Task<IActionResult> GetByInstitutionalId(string institutionalId)
        {
            var result = await _userService.GetByInstitutionalIdAsync(institutionalId);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching user by institutional id {InstitutionalId}: {ErrorMessage}", institutionalId, result.Message);
            return NotFound(result);
        }

        // GET: api/User/{id}/EligibleForLoan
        [HttpGet("{id}/EligibleForLoan")]
        public async Task<IActionResult> IsEligibleForLoan(Guid id)
        {
            var result = await _userService.IsEligibleForLoanAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error checking loan eligibility for user {Id}: {ErrorMessage}", id, result.Message);
            return BadRequest(result);
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaveUserDto saveUserDto)
        {
            var result = await _userService.SaveAsync(saveUserDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // PUT: api/User
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateUserDto updateUserDto)
        {
            var result = await _userService.UpdateAsync(updateUserDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // DELETE: api/User/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _userService.RemoveAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
