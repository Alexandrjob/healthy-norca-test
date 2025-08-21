using HealthyNorca.Data;
using HealthyNorca.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyNorca.Repositories
{
    public class PersonnelRepository : IPersonnelRepository
    {
        private readonly ApplicationDbContext _context;

        public PersonnelRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetEmployeesAsync(Position? position)
        {
            var query = _context.Employees.Include(e => e.Shifts).AsQueryable();

            if (position.HasValue)
            {
                query = query.Where(e => e.Position == position.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<Employee?> GetEmployeeAsync(int id)
        {
            return await _context.Employees.Include(e => e.Shifts).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> EmployeeExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }

        public async Task<List<Employee>> GetAllEmployeesWithShiftsAsync()
        {
            return await _context.Employees.Include(e => e.Shifts).ToListAsync();
        }
    }
}