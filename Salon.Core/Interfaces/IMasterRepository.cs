using Salon.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Core.Interfaces
{
    public interface IMasterRepository
    {
        Task<Master> GetByIdAsync(int id);
        Task<List<Master>> GetAllAsync();
        Task<List<Master>> GetByServiceAsync(int serviceId);
        Task<Master> AddAsync(Master master);
        Task UpdateAsync(Master master);
    }
}