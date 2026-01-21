using Salon.Core.Enums;

namespace Salon.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Навигационные свойства
        public virtual ICollection<Booking> Bookings { get; set; }
        public string Name { get; internal set; }
        public bool IsActive { get; internal set; }

       
    }
}