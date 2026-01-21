using System;

namespace Salon.Core.Entities
{
    public class TimeSlot
    {
        public TimeSpan Time { get; set; }
        public bool IsAvailable { get; set; }
        public string Status { get; set; } // "available", "booked", "break", "unavailable"
        public int? BookingId { get; set; }
        public string ClientName { get; set; }

        public TimeSlot() { }

        public TimeSlot(TimeSpan time, bool isAvailable, string status = "available")
        {
            Time = time;
            IsAvailable = isAvailable;
            Status = status;
        }
    }
}