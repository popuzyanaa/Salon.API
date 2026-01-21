using Microsoft.AspNetCore.Mvc;
using Salon.Core.Interfaces;
using Salon.Core.DTOs;

namespace Salon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MastersController : ControllerBase
    {
        private readonly IMasterRepository _masterRepository;
        private readonly ILogger<MastersController> _logger;

        public MastersController(IMasterRepository masterRepository, ILogger<MastersController> logger)
        {
            _masterRepository = masterRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<MasterDto>>> GetMasters()
        {
            try
            {
                _logger.LogInformation("Запрос списка мастеров");

                var masters = await _masterRepository.GetAllAsync();
                var dtos = masters.Select(MapToDto).ToList();

                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка мастеров");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MasterDto>> GetMaster(int id)
        {
            try
            {
                _logger.LogInformation("Запрос мастера {MasterId}", id);

                var master = await _masterRepository.GetByIdAsync(id);
                if (master == null)
                {
                    _logger.LogWarning("Мастер {MasterId} не найден", id);
                    return NotFound(new { message = "Мастер не найден" });
                }

                return Ok(MapToDto(master));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении мастера {MasterId}", id);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("service/{serviceId}")]
        public async Task<ActionResult<List<MasterDto>>> GetMastersByService(int serviceId)
        {
            try
            {
                _logger.LogInformation("Запрос мастеров для услуги {ServiceId}", serviceId);

                var masters = await _masterRepository.GetByServiceAsync(serviceId);
                var dtos = masters.Select(MapToDto).ToList();

                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении мастеров для услуги {ServiceId}", serviceId);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        private MasterDto MapToDto(Core.Entities.Master master)
        {
            return new MasterDto
            {
                Id = master.Id,
                Name = master.Name,
                Email = master.Email,
                Phone = master.Phone,
                Specialization = master.Specialization,
                Rating = master.Rating,
                ReviewsCount = master.ReviewsCount,
                Color = master.Color,
                IsActive = master.IsActive,
                Services = master.MasterServices?.Select(ms => new ServiceDto
                {
                    Id = ms.Service.Id,
                    Name = ms.Service.Name,
                    Description = ms.Service.Description,
                    Price = ms.Service.Price,
                    Duration = ms.Service.Duration,
                    Category = ms.Service.Category,
                    Emoji = ms.Service.Emoji,
                    IsActive = ms.Service.IsActive
                }).ToList() ?? new List<ServiceDto>(),
                WorkingHours = master.WorkingHours?.Select(wh => new WorkingHoursDto
                {
                    DayOfWeek = wh.DayOfWeek,
                    StartTime = wh.StartTime,
                    EndTime = wh.EndTime,
                    IsWorking = wh.IsWorking
                }).ToList() ?? new List<WorkingHoursDto>()
            };
        }
    }
}