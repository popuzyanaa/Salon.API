using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Salon.Core.DTOs;
using Salon.Core.Services;
using System.Security.Claims;

namespace Salon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(Core.DTOs.LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Попытка входа пользователя: {Email}", request.Email);
                var result = await _authService.LoginAsync(request);
                _logger.LogInformation("Успешный вход пользователя: {Email}", request.Email);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Ошибка авторизации для {Email}: {Message}", request.Email, ex.Message);
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при входе пользователя {Email}", request.Email);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(Core.DTOs.RegisterRequest request)
        {
            try
            {
                _logger.LogInformation("Регистрация нового пользователя: {Email}", request.Email);
                var result = await _authService.RegisterAsync(request);
                _logger.LogInformation("Успешная регистрация пользователя: {Email}", request.Email);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Ошибка регистрации: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при регистрации пользователя {Email}", request.Email);
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return Unauthorized(new { message = "Токен не содержит идентификатора пользователя" });
                }

                var userId = int.Parse(userIdClaim);
                var user = await _authService.GetCurrentUserAsync(userId);

                if (user == null)
                {
                    return Unauthorized(new { message = "Пользователь не найден" });
                }

                return Ok(user);
            }
            catch (FormatException)
            {
                _logger.LogWarning("Неверный формат идентификатора пользователя в токене");
                return Unauthorized(new { message = "Неверный формат токена" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении данных пользователя");
                return StatusCode(500, new { message = "Произошла внутренняя ошибка сервера" });
            }
        }
    }
}