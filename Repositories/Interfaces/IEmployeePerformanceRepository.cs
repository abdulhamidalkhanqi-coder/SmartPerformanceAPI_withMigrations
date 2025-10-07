using System.Collections.Generic;
using System.Threading.Tasks;
using SmartPerformanceAPI.Models;

namespace SmartPerformanceAPI.Repositories.Interfaces
{
    public interface IEmployeePerformanceRepository
    {
        Task<IEnumerable<EmployeePerformance>> GetAllAsync();
        Task<EmployeePerformance?> GetByIdAsync(int id);
        Task AddAsync(EmployeePerformance perf);
        Task UpdateAsync(EmployeePerformance perf);
        Task DeleteAsync(int id);
        Task<IEnumerable<EmployeePerformance>> GetByEmployeeIdAsync(int employeeId);
    }
}
