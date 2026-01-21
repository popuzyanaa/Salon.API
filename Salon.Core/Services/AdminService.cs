using Salon.Core.DTOs;
using Salon.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Salon.Core.Services
{
    public class AdminService : IAdminService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMasterRepository _masterRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IUserRepository _userRepository;

        public AdminService(
            IBookingRepository bookingRepository,
            IMasterRepository masterRepository,
            IServiceRepository serviceRepository,
            IUserRepository userRepository)
        {
            _bookingRepository = bookingRepository;
            _masterRepository = masterRepository;
            _serviceRepository = serviceRepository;
            _userRepository = userRepository;
        }

        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            var masters = await _masterRepository.GetAllAsync();
            var services = await _serviceRepository.GetAllAsync();

            var totalRevenue = bookings
                .Where(b => b.Status == Enums.BookingStatus.Completed)
                .Sum(b => b.Price);

            var completedServices = bookings
                .Count(b => b.Status == Enums.BookingStatus.Completed);

            var cancelledServices = bookings
                .Count(b => b.Status == Enums.BookingStatus.Cancelled);

            var averageTicket = completedServices > 0 ? totalRevenue / completedServices : 0;

            var bookingStats = Enum.GetValues<Enums.BookingStatus>()
                .Select(status => new BookingStatusStats
                {
                    Status = status,
                    Label = GetStatusLabel(status),
                    Count = bookings.Count(b => b.Status == status),
                    Percentage = bookings.Count > 0 ? (decimal)bookings.Count(b => b.Status == status) / bookings.Count * 100 : 0,
                    Color = GetStatusColor(status)
                })
                .ToList();

            return new DashboardStats
            {
                TotalBookings = bookings.Count,
                TotalMasters = masters.Count,
                TotalServices = services.Count,
                Revenue = totalRevenue,
                AverageTicket = averageTicket,
                CompletedServices = completedServices,
                CancelledServices = cancelledServices,
                BookingStats = bookingStats
            };
        }

        public async Task<List<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            var bookingService = new BookingService(_bookingRepository, _serviceRepository, _masterRepository, null);

            var dtos = new List<BookingDto>();
            foreach (var booking in bookings)
            {
                dtos.Add(await bookingService.UpdateBookingStatusAsync(booking.Id, booking.Status));
            }

            return dtos;
        }

        public async Task<List<MasterDto>> GetAllMastersAsync()
        {
            var masters = await _masterRepository.GetAllAsync();
            return masters.Select(m => new MasterDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Specialization = m.Specialization,
                Rating = m.Rating,
                ReviewsCount = m.ReviewsCount,
                Color = m.Color,
                IsActive = m.IsActive
            }).ToList();
        }

        public async Task<List<ServiceDto>> GetAllServicesAsync()
        {
            var services = await _serviceRepository.GetAllAsync();
            return services.Select(s => new ServiceDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price,
                Duration = s.Duration,
                Category = s.Category,
                Emoji = s.Emoji,
                IsActive = s.IsActive,
                OldPrice = s.OldPrice,
                Popularity = s.Popularity
            }).ToList();
        }

        public async Task<BookingDto> UpdateBookingStatusAsync(int bookingId, Enums.BookingStatus status)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new ArgumentException("Запись не найдена");

            booking.Status = status;
            booking.UpdatedAt = DateTime.UtcNow;
            await _bookingRepository.UpdateAsync(booking);

            var bookingService = new BookingService(_bookingRepository, _serviceRepository, _masterRepository, null);
            return await bookingService.UpdateBookingStatusAsync(bookingId, status);
        }

        private string GetStatusLabel(Enums.BookingStatus status)
        {
            return status switch
            {
                Enums.BookingStatus.Pending => "Ожидание",
                Enums.BookingStatus.Confirmed => "Подтверждено",
                Enums.BookingStatus.Completed => "Завершено",
                Enums.BookingStatus.Cancelled => "Отменено",
                Enums.BookingStatus.NoShow => "Неявка",
                _ => status.ToString()
            };
        }

        private string GetStatusColor(Enums.BookingStatus status)
        {
            return status switch
            {
                Enums.BookingStatus.Pending => "bg-yellow-400",
                Enums.BookingStatus.Confirmed => "bg-green-400",
                Enums.BookingStatus.Completed => "bg-blue-400",
                Enums.BookingStatus.Cancelled => "bg-red-400",
                Enums.BookingStatus.NoShow => "bg-gray-400",
                _ => "bg-gray-200"
            };
        }
    }
}