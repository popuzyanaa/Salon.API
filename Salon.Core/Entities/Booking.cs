using Salon.Core.Enums;
using System;

namespace Salon.Core.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public string BookingNumber { get; set; }
        public int UserId { get; set; }
        public int ServiceId { get; set; }
        public int? MasterId { get; set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Price { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientEmail { get; set; }
        public string Comment { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Навигационные свойства
        public virtual User User { get; set; }
        public virtual Service Service { get; set; }
        public virtual Master Master { get; set; }

        public Booking()
        {
            CreatedAt = DateTime.UtcNow;
            Status = BookingStatus.Pending;
        }
    }
}