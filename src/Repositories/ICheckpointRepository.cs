using HealthyNorca.Models;
using System.Threading.Tasks;

namespace HealthyNorca.Repositories
{
    public interface ICheckpointRepository
    {
        Task<Employee?> GetEmployeeWithShiftsAsync(int employeeId);
        void AddShift(Shift shift);
        void UpdateShift(Shift shift);
        Task SaveChangesAsync();
    }
}