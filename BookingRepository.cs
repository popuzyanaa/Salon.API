using Microsoft.EntityFrameworkCore;
using Salon.Core.Entities;
using Salon.Core.Interfaces;
using Salon.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Salon.Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Master)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Booking> GetByNumberAsync(string bookingNumber)
        {
            return await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Master)
                .FirstOrDefaultAsync(b => b.BookingNumber == bookingNumber);
        }

        public async Task<List<Booking>> GetUserBookingsAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Master)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ThenByDescending(b => b.StartTime)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByDateAsync(DateTime date)
        {
            return await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Master)
                .Include(b => b.User)
                .Where(b => b.BookingDate.Date == date.Date)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByMasterAndDateAsync(int masterId, DateTime date)
        {
            return await _context.Bookings
                .Where(b => b.MasterId == masterId && b.BookingDate.Date == date.Date)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Master)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking> AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsTimeSlotAvailableAsync(int masterId, DateTime date, TimeSpan startTime, int duration)
        {
            var endTime = startTime.Add(TimeSpan.FromMinutes(duration));

            var conflictingBookings = await _context.Bookings
                .Where(b => b.MasterId == masterId &&
                           b.BookingDate.Date == date.Date &&
                           b.Status != Core.Enums.BookingStatus.Cancelled &&
                           ((b.StartTime <= startTime && b.EndTime > startTime) ||
                            (b.StartTime < endTime && b.EndTime >= endTime) ||
                            (b.StartTime >= startTime && b.EndTime <= endTime)))
                .ToListAsync();

            return !conflictingBookings.Any();
        }

        public async Task<List<TimeSpan>> GetAvailableTimeSlotsAsync(int masterId, DateTime date, int serviceDuration)
        {
            var slots = new List<TimeSpan>();
            var workStart = new TimeSpan(9, 0, 0);
            var workEnd = new TimeSpan(21, 0, 0);
            var interval = TimeSpan.FromMinutes(30);

            var existingBookings = await GetByMasterAndDateAsync(masterId, date);

            for (var time = workStart; time <= workEnd - TimeSpan.FromMinutes(serviceDuration); time = time.Add(interval))
            {
                var isAvailable = await IsTimeSlotAvailableAsync(masterId, date, time, serviceDuration);
                if (isAvailable)
                {
                    slots.Add(time);
                }
            }

            return slots;
        }
    }
}