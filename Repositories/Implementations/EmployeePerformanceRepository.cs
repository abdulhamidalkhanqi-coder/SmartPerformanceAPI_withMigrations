using Microsoft.EntityFrameworkCore;
using SmartPerformanceAPI.Data;
using SmartPerformanceAPI.Models;
using SmartPerformanceAPI.Repositories.Interfaces;

namespace SmartPerformanceAPI.Repositories.Implementations
{
    public class EmployeePerformanceRepository : IEmployeePerformanceRepository
    {
        private readonly AppDbContext _context;
        public EmployeePerformanceRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<EmployeePerformance>> GetAllAsync()
        {
            return await _context.EmployeePerformances
                .Include(ep => ep.Employee)
                .Include(ep => ep.Metric)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<EmployeePerformance?> GetByIdAsync(int id)
        {
            return await _context.EmployeePerformances
                .Include(ep => ep.Employee)
                .Include(ep => ep.Metric)
                .FirstOrDefaultAsync(ep => ep.Id == id);
        }

        public async Task AddAsync(EmployeePerformance perf)
        {
            await _context.EmployeePerformances.AddAsync(perf);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EmployeePerformance perf)
        {
            _context.EmployeePerformances.Update(perf);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _context.EmployeePerformances.FindAsync(id);
            if (p != null)
            {
                _context.EmployeePerformances.Remove(p);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<EmployeePerformance>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.EmployeePerformances
                .Include(ep => ep.Metric)
                .Where(ep => ep.EmployeeId == employeeId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
