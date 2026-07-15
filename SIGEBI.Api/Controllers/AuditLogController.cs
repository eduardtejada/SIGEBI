using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Reports;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;
        private readonly ILogger<AuditLogController> _logger;

        public AuditLogController(IAuditLogService auditLogService, ILogger<AuditLogController> logger)
        {
            _auditLogService = auditLogService;
            _logger = logger;
        }

        // GET: api/AuditLog
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _auditLogService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching audit logs: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/AuditLog/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _auditLogService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching audit log {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/AuditLog/Module/{module}
        [HttpGet("Module/{module}")]
        public async Task<IActionResult> GetByModule(string module)
        {
            var result = await _auditLogService.GetByModuleAsync(module);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching audit logs for module {Module}: {ErrorMessage}", module, result.Message);
            return BadRequest(result);
        }

        // GET: api/AuditLog/Actor/{actor}
        [HttpGet("Actor/{actor}")]
        public async Task<IActionResult> GetByActor(string actor)
        {
            var result = await _auditLogService.GetByActorAsync(actor);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching audit logs for actor {Actor}: {ErrorMessage}", actor, result.Message);
            return BadRequest(result);
        }

        // GET: api/AuditLog/DateRange?from=2026-01-01&to=2026-01-31
        [HttpGet("DateRange")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _auditLogService.GetByDateRangeAsync(from, to);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching audit logs between {From} and {To}: {ErrorMessage}", from, to, result.Message);
            return BadRequest(result);
        }

        // POST: api/AuditLog
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaveAuditLogDto saveAuditLogDto)
        {
            var result = await _auditLogService.SaveAsync(saveAuditLogDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
