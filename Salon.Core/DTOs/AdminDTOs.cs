using Salon.Core.Enums;
using System.Collections.Generic;

namespace Salon.Core.DTOs
{
    public class DashboardStats
    {
        public int TotalBookings { get; set; }
        public int TotalMasters { get; set; }
        public int TotalServices { get; set; }
        public decimal Revenue { get; set; }
        public decimal AverageTicket { get; set; }
        public int CompletedServices { get; set; }
        public int CancelledServices { get; set; }
        public List<BookingStatusStats> BookingStats { get; set; } = new();
    }

    public class BookingStatusStats
    {
        public BookingStatus Status { get; set; }
        public string Label { get; set; }
        public int Count { get; set; }
        public decimal Percentage { get; set; }
        public string Color { get; set; }
    }
}