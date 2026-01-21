using Salon.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Core.Interfaces
{
    public interface IServiceRepository
    {
        Task<Service> GetByIdAsync(int id);
        Task<List<Service>> GetAllAsync();
        Task<List<Service>> GetByCategoryAsync(string category);
        Task<Service> AddAsync(Service service);
        Task UpdateAsync(Service service);
        Task DeleteAsync(int id);
    }
}