using HealthyNorca.Data;
using HealthyNorca.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HealthyNorca.Repositories
{
    public class CheckpointRepository : ICheckpointRepository
    {
        private readonly ApplicationDbContext _context;

        public CheckpointRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Employee?> GetEmployeeWithShiftsAsync(int employeeId)
        {
            return await _context.Employees.Include(e => e.Shifts).FirstOrDefaultAsync(e => e.Id == employeeId);
        }

        public void AddShift(Shift shift)
        {
            _context.Shifts.Add(shift);
        }

        public void UpdateShift(Shift shift)
        {
            _context.Shifts.Update(shift);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}