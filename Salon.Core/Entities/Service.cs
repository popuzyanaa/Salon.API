using System.Collections.Generic;

namespace Salon.Core.Entities
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; } // в минутах
        public string Category { get; set; }
        public string Emoji { get; set; }
        public bool IsActive { get; set; }
        public decimal? OldPrice { get; set; }
        public int Popularity { get; set; }

        // Навигационные свойства
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<MasterService> MasterServices { get; set; }

        public Service()
        {
            Bookings = new HashSet<Booking>();
            MasterServices = new HashSet<MasterService>();
        }
    }
}