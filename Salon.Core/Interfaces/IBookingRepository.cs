using Salon.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Salon.Core.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking> GetByIdAsync(int id);
        Task<Booking> GetByNumberAsync(string bookingNumber);
        Task<List<Booking>> GetUserBookingsAsync(int userId);
        Task<List<Booking>> GetByDateAsync(DateTime date);
        Task<List<Booking>> GetByMasterAndDateAsync(int masterId, DateTime date);
        Task<List<Booking>> GetAllAsync();
        Task<Booking> AddAsync(Booking booking);
        Task UpdateAsync(Booking booking);
        Task<bool> IsTimeSlotAvailableAsync(int masterId, DateTime date, TimeSpan startTime, int duration);
        Task<List<TimeSpan>> GetAvailableTimeSlotsAsync(int masterId, DateTime date, int serviceDuration);
    }
}