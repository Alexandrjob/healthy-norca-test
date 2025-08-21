using HealthyNorca.Data;
using HealthyNorca.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HealthyNorca.Repositories
{
    public class ViolationRepository : IViolationRepository
    {
        private readonly ApplicationDbContext _context;

        public ViolationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddViolation(Violation violation)
        {
            _context.Violations.Add(violation);
        }

        public async Task<int> GetMonthlyViolationsCountAsync(int employeeId)
        {
            return await _context.Violations.CountAsync(v => v.EmployeeId == employeeId && v.Date.Month == DateTime.Now.Month);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
