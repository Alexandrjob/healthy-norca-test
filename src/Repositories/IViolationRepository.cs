using HealthyNorca.Models;
using System.Threading.Tasks;

namespace HealthyNorca.Repositories
{
    public interface IViolationRepository
    {
        void AddViolation(Violation violation);
        Task<int> GetMonthlyViolationsCountAsync(int employeeId);
        Task SaveChangesAsync();
    }
}
