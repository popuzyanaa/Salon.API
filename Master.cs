using System.Collections.Generic;

namespace Salon.Core.Entities
{
    public class Master
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Specialization { get; set; }
        public decimal Rating { get; set; }
        public int ReviewsCount { get; set; }
        public string Color { get; set; }
        public bool IsActive { get; set; }
        public int? UserId { get; set; } // Связь с пользователем если мастер тоже пользователь

        // Навигационные свойства
        public virtual ICollection<MasterService> MasterServices { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<WorkingHours> WorkingHours { get; set; }
        public virtual User User { get; set; }

        public Master()
        {
            MasterServices = new HashSet<MasterService>();
            Bookings = new HashSet<Booking>();
            WorkingHours = new HashSet<WorkingHours>();
        }
    }
}