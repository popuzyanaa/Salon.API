using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salon.Core.DTOs;
using Salon.Core.Services;

namespace Salon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IAdminService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        [HttpGet("dashboard/stats")]
        public async Task<ActionResult<DashboardStats>> GetDashboardStats()
        {
            try
            {
                _logger.LogInformation("Запрос статистики дашборда");
                var stats = await _adminService.GetDashboardStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении статистики дашборда");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("bookings")]
        public async Task<ActionResult<List<BookingDto>>> GetAllBookings()
        {
            try
            {
                _logger.LogInformation("Запрос всех записей");
                var bookings = await _adminService.GetAllBookingsAsync();
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка записей");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("masters")]
        public async Task<ActionResult<List<MasterDto>>> GetAllMasters()
        {
            try
            {
                _logger.LogInformation("Запрос всех мастеров");
                var masters = await _adminService.GetAllMastersAsync();
                return Ok(masters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка мастеров");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("services")]
        public async Task<ActionResult<List<ServiceDto>>> GetAllServices()
        {
            try
            {
                _logger.LogInformation("Запрос всех услуг");
                var services = await _adminService.GetAllServicesAsync();
                return Ok(services);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка услуг");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpPost("bookings/{id}/status")]
        public async Task<ActionResult<BookingDto>> UpdateBookingStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            try
            {
                _logger.LogInformation("Обновление статуса записи {BookingId} на {Status}", id, request.Status);
                var booking = await _adminService.UpdateBookingStatusAsync(id, request.Status);
                return Ok(booking);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Ошибка обновления статуса записи: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении статуса записи {BookingId}", id);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }
    }
}