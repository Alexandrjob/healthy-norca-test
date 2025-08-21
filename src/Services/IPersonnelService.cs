using HealthyNorca.Dtos;
using HealthyNorca.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyNorca.Services
{
    public interface IPersonnelService
    {
        Task<IEnumerable<EmployeeWithViolationsDto>> GetEmployeesAsync(string? position);
        Task<Employee?> GetEmployeeAsync(int id);
        Task<Employee> PostEmployeeAsync(EmployeeCreateDto employeeDto);
        Task<Employee?> PutEmployeeAsync(int id, EmployeeUpdateDto employeeDto);
        Task<bool> DeleteEmployeeAsync(int id);
        IEnumerable<string> GetPositions();
    }
}
