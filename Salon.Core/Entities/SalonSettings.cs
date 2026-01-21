namespace Salon.Core.Entities
{
    public class SalonSettings
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
        public int BookingIntervalMinutes { get; set; }
        public int MaxAdvanceBookingDays { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string SalonName { get; set; }
        public string InstagramUrl { get; set; }
        public string WhatsAppUrl { get; set; }
        public string TelegramUrl { get; set; }
        public TimeSpan WorkDayStart { get; set; }
        public TimeSpan WorkDayEnd { get; set; }
        public TimeSpan WeekendStart { get; set; }
        public TimeSpan WeekendEnd { get; set; }
        public bool EmailNotifications { get; set; }
        public bool SmsNotifications { get; set; }
        public bool RemindersEnabled { get; set; }
        public int ReminderTimeHours { get; set; }
        public int MaxBookingsPerSlot { get; set; }
    }
}