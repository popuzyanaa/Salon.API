using System;
using System.ComponentModel.DataAnnotations;
using Salon.Core.Enums;

namespace Salon.Core.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public string BookingNumber { get; set; }
        public ServiceDto Service { get; set; }
        public MasterDto Master { get; set; }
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
    }

    public class CreateBookingRequest
    {
        [Required]
        public int ServiceId { get; set; }

        public int? MasterId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public string ClientName { get; set; }

        [Required, Phone]
        public string ClientPhone { get; set; }

        [EmailAddress]
        public string ClientEmail { get; set; }

        public string Comment { get; set; }
        public bool Notifications { get; set; } = true;
    }

    public class TimeSlotDto
    {
        public TimeSpan Time { get; set; }
        public bool Available { get; set; }
        public string Status { get; set; }
    }

    public class AvailableSlotsRequest
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        public int ServiceId { get; set; }

        public int? MasterId { get; set; }
    }

    public class UpdateStatusRequest
    {
        public BookingStatus Status { get; set; }
    }
}