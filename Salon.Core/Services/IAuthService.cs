using Salon.Core.DTOs;
using System.Threading.Tasks;

namespace Salon.Core.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<UserDto> RegisterAsync(RegisterRequest request);
        Task<UserDto> GetCurrentUserAsync(int userId);
        Task RegisterAsync(Microsoft.AspNetCore.Identity.Data.RegisterRequest request);
    }
}