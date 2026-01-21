using Salon.Core.Enums;
using System.Collections.Generic;
using System;

namespace Salon.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        // Навигационные свойства
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }

        public User()
        {
            Bookings = new HashSet<Booking>();
            Notifications = new HashSet<Notification>();
        }
    }
}