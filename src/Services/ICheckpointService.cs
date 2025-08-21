using HealthyNorca.Models;
using System.Threading.Tasks;

namespace HealthyNorca.Services
{
    public interface ICheckpointService
    {
        Task<Shift> StartShiftAsync(int employeeId);
        Task<Shift?> EndShiftAsync(int employeeId);
    }
}
