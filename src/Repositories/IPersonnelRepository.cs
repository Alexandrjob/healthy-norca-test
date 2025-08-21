using HealthyNorca.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyNorca.Repositories
{
    public interface IPersonnelRepository
    {
        Task<IEnumerable<Employee>> GetEmployeesAsync(Position? position);
        Task<Employee?> GetEmployeeAsync(int id);
        Task<Employee> AddEmployeeAsync(Employee employee);
        Task<Employee> UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int id);
        Task<bool> EmployeeExistsAsync(int id);
        Task<List<Employee>> GetAllEmployeesWithShiftsAsync();
    }
}