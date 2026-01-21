using Salon.Core.Enums;

namespace Salon.Core.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public string Initials { get; set; }
    }

    public class UpdateProfileRequest
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}