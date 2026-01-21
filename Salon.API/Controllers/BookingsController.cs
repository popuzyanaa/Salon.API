using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salon.Core.DTOs;
using Salon.Core.Services;

namespace Salon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(IBookingService bookingService, ILogger<BookingsController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                _logger.LogInformation("Создание записи пользователем {UserId}", userId);

                var booking = await _bookingService.CreateBookingAsync(request, userId);
                _logger.LogInformation("Запись создана успешно: {BookingNumber}", booking.BookingNumber);

                return Ok(booking);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Ошибка создания записи: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании записи");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("available-slots")]
        public async Task<ActionResult<List<TimeSlotDto>>> GetAvailableSlots(
            [FromQuery] AvailableSlotsRequest request)
        {
            try
            {
                _logger.LogInformation("Запрос доступных слотов для услуги {ServiceId} на {Date}",
                    request.ServiceId, request.Date);

                var slots = await _bookingService.GetAvailableTimeSlotsAsync(request);
                return Ok(slots);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Ошибка получения слотов: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении доступных слотов");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("my-bookings")]
        public async Task<ActionResult<List<BookingDto>>> GetMyBookings()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                _logger.LogInformation("Запрос списка записей пользователя {UserId}", userId);

                var bookings = await _bookingService.GetUserBookingsAsync(userId);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка записей");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult> CancelBooking(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                _logger.LogInformation("Отмена записи {BookingId} пользователем {UserId}", id, userId);

                await _bookingService.CancelBookingAsync(id, userId);
                _logger.LogInformation("Запись {BookingId} отменена успешно", id);

                return Ok(new { message = "Запись успешно отменена" });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Ошибка отмены записи: {Message}", ex.Message);
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отмене записи {BookingId}", id);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }
    }
}