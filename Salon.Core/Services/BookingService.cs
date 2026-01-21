using Salon.Core.DTOs;
using Salon.Core.Entities;
using Salon.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Salon.Core.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IMasterRepository _masterRepository;
        private readonly INotificationService _notificationService;

        public BookingService(
            IBookingRepository bookingRepository,
            IServiceRepository serviceRepository,
            IMasterRepository masterRepository,
            INotificationService notificationService)
        {
            _bookingRepository = bookingRepository;
            _serviceRepository = serviceRepository;
            _masterRepository = masterRepository;
            _notificationService = notificationService;
        }

        public async Task<BookingDto> CreateBookingAsync(CreateBookingRequest request, int userId)
        {
            var service = await _serviceRepository.GetByIdAsync(request.ServiceId);
            if (service == null)
                throw new ArgumentException("Услуга не найдена");

            // Если мастер не указан, находим доступного мастера для этой услуги
            var masterId = request.MasterId;
            if (!masterId.HasValue)
            {
                var availableMasters = await _masterRepository.GetByServiceAsync(request.ServiceId);
                var master = availableMasters.FirstOrDefault();
                if (master == null)
                    throw new ArgumentException("Нет доступных мастеров для этой услуги");
                masterId = master.Id;
            }

            // Проверяем доступность времени
            var isAvailable = await _bookingRepository.IsTimeSlotAvailableAsync(
                masterId.Value, request.BookingDate, request.StartTime, service.Duration);

            if (!isAvailable)
                throw new ArgumentException("Выбранное время недоступно");

            var booking = new Booking
            {
                BookingNumber = GenerateBookingNumber(),
                UserId = userId,
                ServiceId = request.ServiceId,
                MasterId = masterId,
                BookingDate = request.BookingDate.Date,
                StartTime = request.StartTime,
                EndTime = request.StartTime.Add(TimeSpan.FromMinutes(service.Duration)),
                Price = service.Price,
                ClientName = request.ClientName,
                ClientPhone = request.ClientPhone,
                ClientEmail = request.ClientEmail,
                Comment = request.Comment,
                Status = Enums.BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var createdBooking = await _bookingRepository.AddAsync(booking);
            return await MapToBookingDto(createdBooking);
        }

        public async Task<List<TimeSlotDto>> GetAvailableTimeSlotsAsync(AvailableSlotsRequest request)
        {
            var service = await _serviceRepository.GetByIdAsync(request.ServiceId);
            if (service == null)
                throw new ArgumentException("Услуга не найдена");

            var masters = request.MasterId.HasValue
                ? new List<Master> { await _masterRepository.GetByIdAsync(request.MasterId.Value) }
                : await _masterRepository.GetByServiceAsync(request.ServiceId);

            var slots = new List<TimeSlotDto>();
            var workStart = new TimeSpan(9, 0, 0);
            var workEnd = new TimeSpan(21, 0, 0);
            var interval = TimeSpan.FromMinutes(30);

            foreach (var master in masters.Where(m => m != null))
            {
                var availableSlots = await _bookingRepository.GetAvailableTimeSlotsAsync(
                    master.Id, request.Date, service.Duration);

                foreach (var slot in availableSlots)
                {
                    slots.Add(new TimeSlotDto
                    {
                        Time = slot,
                        Available = true,
                        Status = "available"
                    });
                }
            }

            return slots.OrderBy(s => s.Time).ToList();
        }

        public async Task<List<BookingDto>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
            var dtos = new List<BookingDto>();

            foreach (var booking in bookings)
            {
                dtos.Add(await MapToBookingDto(booking));
            }

            return dtos;
        }

        public async Task CancelBookingAsync(int bookingId, int userId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null || booking.UserId != userId)
                throw new UnauthorizedAccessException("Запись не найдена или у вас нет прав для ее отмены");

            booking.Status = Enums.BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.UtcNow;
            await _bookingRepository.UpdateAsync(booking);

            // Создаем уведомление об отмене
            await _notificationService.CreateNotificationAsync(
                userId,
                "Запись отменена",
                $"Ваша запись на {booking.BookingDate:dd.MM.yyyy} отменена",
                Enums.NotificationType.Info,
                "booking",
                booking.Id);
        }

        public async Task<BookingDto> UpdateBookingStatusAsync(int bookingId, Enums.BookingStatus status)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new ArgumentException("Запись не найдена");

            booking.Status = status;
            booking.UpdatedAt = DateTime.UtcNow;
            await _bookingRepository.UpdateAsync(booking);

            return await MapToBookingDto(booking);
        }

        private string GenerateBookingNumber()
        {
            return "BK" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }

        private async Task<BookingDto> MapToBookingDto(Booking booking)
        {
            var service = await _serviceRepository.GetByIdAsync(booking.ServiceId);
            var master = booking.MasterId.HasValue ? await _masterRepository.GetByIdAsync(booking.MasterId.Value) : null;

            return new BookingDto
            {
                Id = booking.Id,
                BookingNumber = booking.BookingNumber,
                Service = service == null ? null : new ServiceDto
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description,
                    Price = service.Price,
                    Duration = service.Duration,
                    Category = service.Category,
                    Emoji = service.Emoji,
                    IsActive = service.IsActive
                },
                Master = master == null ? null : new MasterDto
                {
                    Id = master.Id,
                    Name = master.Name,
                    Email = master.Email,
                    Phone = master.Phone,
                    Specialization = master.Specialization,
                    Rating = master.Rating,
                    ReviewsCount = master.ReviewsCount,
                    Color = master.Color,
                    IsActive = master.IsActive
                },
                BookingDate = booking.BookingDate,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                Price = booking.Price,
                ClientName = booking.ClientName,
                ClientPhone = booking.ClientPhone,
                ClientEmail = booking.ClientEmail,
                Comment = booking.Comment,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt
            };
        }
    }
}