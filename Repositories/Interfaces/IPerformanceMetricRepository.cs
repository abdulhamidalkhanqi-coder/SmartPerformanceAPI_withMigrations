using System.Collections.Generic;
using System.Threading.Tasks;
using SmartPerformanceAPI.Models;

namespace SmartPerformanceAPI.Repositories.Interfaces
{
    public interface IPerformanceMetricRepository
    {
        Task<IEnumerable<PerformanceMetric>> GetAllAsync();
        Task<PerformanceMetric?> GetByIdAsync(int id);
        Task AddAsync(PerformanceMetric metric);
        Task UpdateAsync(PerformanceMetric metric);
        Task DeleteAsync(int id);
    }
}
