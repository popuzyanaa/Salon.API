using Microsoft.AspNetCore.Mvc;
using Salon.Core.Interfaces;
using Salon.Core.DTOs;

namespace Salon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly ILogger<ServicesController> _logger;

        public ServicesController(IServiceRepository serviceRepository, ILogger<ServicesController> logger)
        {
            _serviceRepository = serviceRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<ServiceDto>>> GetServices([FromQuery] string category = null)
        {
            try
            {
                _logger.LogInformation("Запрос списка услуг. Категория: {Category}", category ?? "все");

                List<Core.Entities.Service> services;
                if (!string.IsNullOrEmpty(category))
                    services = await _serviceRepository.GetByCategoryAsync(category);
                else
                    services = await _serviceRepository.GetAllAsync();

                var dtos = services.Select(MapToDto).ToList();
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка услуг");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceDto>> GetService(int id)
        {
            try
            {
                _logger.LogInformation("Запрос услуги {ServiceId}", id);

                var service = await _serviceRepository.GetByIdAsync(id);
                if (service == null)
                {
                    _logger.LogWarning("Услуга {ServiceId} не найдена", id);
                    return NotFound(new { message = "Услуга не найдена" });
                }

                return Ok(MapToDto(service));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении услуги {ServiceId}", id);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        private ServiceDto MapToDto(Core.Entities.Service service)
        {
            return new ServiceDto
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                Duration = service.Duration,
                Category = service.Category,
                Emoji = service.Emoji,
                IsActive = service.IsActive,
                OldPrice = service.OldPrice,
                Popularity = service.Popularity
            };
        }
    }
}