using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Dtos.Notifications;
using SIGEBI.Application.Interfaces;

namespace SIGEBI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        // GET: api/Notification
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _notificationService.GetAllAsync();

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching notifications: {ErrorMessage}", result.Message);
            return BadRequest(result);
        }

        // GET: api/Notification/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _notificationService.GetByIdAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching notification {Id}: {ErrorMessage}", id, result.Message);
            return NotFound(result);
        }

        // GET: api/Notification/User/{userId}
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var result = await _notificationService.GetByUserIdAsync(userId);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching notifications for user {UserId}: {ErrorMessage}", userId, result.Message);
            return BadRequest(result);
        }

        // GET: api/Notification/User/{userId}/Unread
        [HttpGet("User/{userId}/Unread")]
        public async Task<IActionResult> GetUnreadByUserId(Guid userId)
        {
            var result = await _notificationService.GetUnreadByUserIdAsync(userId);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            _logger.LogError("Error fetching unread notifications for user {UserId}: {ErrorMessage}", userId, result.Message);
            return BadRequest(result);
        }

        // POST: api/Notification
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaveNotificationDto saveNotificationDto)
        {
            var result = await _notificationService.SaveAsync(saveNotificationDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // PUT: api/Notification
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateNotificationDto updateNotificationDto)
        {
            var result = await _notificationService.UpdateAsync(updateNotificationDto);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // DELETE: api/Notification/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _notificationService.RemoveAsync(id);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
