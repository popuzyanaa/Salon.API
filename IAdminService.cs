using Salon.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Core.Services
{
    public interface IAdminService
    {
        Task<DashboardStats> GetDashboardStatsAsync();
        Task<List<BookingDto>> GetAllBookingsAsync();
        Task<List<MasterDto>> GetAllMastersAsync();
        Task<List<ServiceDto>> GetAllServicesAsync();
        Task<BookingDto> UpdateBookingStatusAsync(int bookingId, BookingStatus status);
    }
}