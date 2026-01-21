using Salon.Core.DTOs;
using Salon.Core.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Core.Services
{
    public interface IBookingService
    {
        Task<BookingDto> CreateBookingAsync(CreateBookingRequest request, int userId);
        Task<List<TimeSlotDto>> GetAvailableTimeSlotsAsync(AvailableSlotsRequest request);
        Task<List<BookingDto>> GetUserBookingsAsync(int userId);
        Task CancelBookingAsync(int bookingId, int userId);
        Task<BookingDto> UpdateBookingStatusAsync(int bookingId, BookingStatus status);
    }
}