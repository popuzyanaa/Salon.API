using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salon.Core.Services;
using Salon.Core.DTOs;

namespace Salon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(INotificationService notificationService, ILogger<NotificationsController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<NotificationDto>>> GetNotifications([FromQuery] bool unreadOnly = false)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                _logger.LogInformation("Запрос уведомлений пользователя {UserId}", userId);

                var notifications = await _notificationService.GetUserNotificationsAsync(userId, unreadOnly);
                var dtos = notifications.Select(MapToDto).ToList();

                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении уведомлений");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                var count = await _notificationService.GetUnreadCountAsync(userId);

                return Ok(new { count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении количества непрочитанных уведомлений");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpPost("{id}/read")]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                _logger.LogInformation("Пометка уведомления {NotificationId} как прочитанного", id);

                await _notificationService.MarkAsReadAsync(id, userId);

                return Ok(new { message = "Уведомление помечено как прочитанное" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при пометке уведомления как прочитанного");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpPost("read-all")]
        public async Task<ActionResult> MarkAllAsRead()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                _logger.LogInformation("Пометка всех уведомлений как прочитанных для пользователя {UserId}", userId);

                await _notificationService.MarkAllAsReadAsync(userId);

                return Ok(new { message = "Все уведомления помечены как прочитанные" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при пометке всех уведомлений как прочитанных");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        private NotificationDto MapToDto(Core.Entities.Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                Type = notification.Type,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                RelatedEntity = notification.RelatedEntity,
                RelatedEntityId = notification.RelatedEntityId
            };
        }
    }
}