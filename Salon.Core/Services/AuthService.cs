using Salon.Core.DTOs;
using Salon.Core.Entities;
using Salon.Core.Interfaces;
using Salon.Core.Enums;
using System.Threading.Tasks;
using System;

namespace Salon.Core.Services

{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenGenerator _tokenGenerator;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenGenerator tokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;   
            _tokenGenerator = tokenGenerator;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Неверный email или пароль");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("Аккаунт деактивирован");

            var token = _tokenGenerator.GenerateToken(user);
            var userDto = MapToUserDto(user);

            return new LoginResponse
            {
                Token = token,
                User = userDto,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterRequest request)
        {
            if (await _userRepository.EmailExistsAsync(request.Email))
                throw new ArgumentException("Пользователь с таким email уже существует");

            var user = new User
            {
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Name = request.Name,
                Phone = request.Phone,
                Role = UserRole.Client,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.AddAsync(user);
            return MapToUserDto(createdUser);
        }

        public async Task<UserDto> GetCurrentUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user == null ? null : MapToUserDto(user);
        }

        private UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Phone = user.Phone,
                Role = user.Role,
                Initials = GetUserInitials(user.Name)
            };
        }

        private string GetUserInitials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "👤";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2
                ? $"{parts[0][0]}{parts[1][0]}".ToUpper()
                : parts[0][0].ToString().ToUpper();
        }

        public Task RegisterAsync(Microsoft.AspNetCore.Identity.Data.RegisterRequest request)
        {
            throw new NotImplementedException();
        }
    }
}