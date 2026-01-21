using Microsoft.EntityFrameworkCore;
using Salon.Core.Entities;
using Salon.Core.Interfaces;
using Salon.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Service> GetByIdAsync(int id)
        {
            return await _context.Services.FindAsync(id);
        }

        public async Task<List<Service>> GetAllAsync()
        {
            return await _context.Services.Where(s => s.IsActive).ToListAsync();
        }

        public async Task<List<Service>> GetByCategoryAsync(string category)
        {
            return await _context.Services
                .Where(s => s.Category == category && s.IsActive)
                .ToListAsync();
        }

        public async Task<Service> AddAsync(Service service)
        {
            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            return service;
        }

        public async Task UpdateAsync(Service service)
        {
            _context.Services.Update(service);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var service = await GetByIdAsync(id);
            if (service != null)
            {
                service.IsActive = false;
                await UpdateAsync(service);
            }
        }
    }
}