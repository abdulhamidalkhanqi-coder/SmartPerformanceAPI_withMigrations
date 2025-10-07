using Microsoft.EntityFrameworkCore;
using SmartPerformanceAPI.Data;
using SmartPerformanceAPI.Models;
using SmartPerformanceAPI.Repositories.Interfaces;

namespace SmartPerformanceAPI.Repositories.Implementations
{
    public class PerformanceMetricRepository : IPerformanceMetricRepository
    {
        private readonly AppDbContext _context;
        public PerformanceMetricRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<PerformanceMetric>> GetAllAsync()
        {
            return await _context.PerformanceMetrics.AsNoTracking().ToListAsync();
        }

        public async Task<PerformanceMetric?> GetByIdAsync(int id)
        {
            return await _context.PerformanceMetrics.FindAsync(id);
        }

        public async Task AddAsync(PerformanceMetric metric)
        {
            await _context.PerformanceMetrics.AddAsync(metric);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PerformanceMetric metric)
        {
            _context.PerformanceMetrics.Update(metric);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var m = await _context.PerformanceMetrics.FindAsync(id);
            if (m != null)
            {
                _context.PerformanceMetrics.Remove(m);
                await _context.SaveChangesAsync();
            }
        }
    }
}
