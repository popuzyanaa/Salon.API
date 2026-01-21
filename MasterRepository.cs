using Microsoft.EntityFrameworkCore;
using Salon.Core.Entities;
using Salon.Core.Interfaces;
using Salon.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Infrastructure.Repositories
{
    public class MasterRepository : IMasterRepository
    {
        private readonly ApplicationDbContext _context;

        public MasterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Master> GetByIdAsync(int id)
        {
            return await _context.Masters
                .Include(m => m.MasterServices)
                .ThenInclude(ms => ms.Service)
                .Include(m => m.WorkingHours)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Master>> GetAllAsync()
        {
            return await _context.Masters
                .Include(m => m.MasterServices)
                .ThenInclude(ms => ms.Service)
                .Include(m => m.WorkingHours)
                .Where(m => m.IsActive)
                .ToListAsync();
        }

        public async Task<List<Master>> GetByServiceAsync(int serviceId)
        {
            return await _context.Masters
                .Include(m => m.MasterServices)
                .ThenInclude(ms => ms.Service)
                .Where(m => m.MasterServices.Any(ms => ms.ServiceId == serviceId) && m.IsActive)
                .ToListAsync();
        }

        public async Task<Master> AddAsync(Master master)
        {
            _context.Masters.Add(master);
            await _context.SaveChangesAsync();
            return master;
        }

        public async Task UpdateAsync(Master master)
        {
            _context.Masters.Update(master);
            await _context.SaveChangesAsync();
        }
    }
}