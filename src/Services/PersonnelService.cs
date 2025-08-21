using HealthyNorca.Dtos;
using HealthyNorca.Models;
using HealthyNorca.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace HealthyNorca.Services
{
    public class PersonnelService : IPersonnelService
    {
        private readonly IPersonnelRepository _personnelRepository;
        private readonly IViolationRepository _violationRepository;

        public PersonnelService(IPersonnelRepository personnelRepository, IViolationRepository violationRepository)
        {
            _personnelRepository = personnelRepository;
            _violationRepository = violationRepository;
        }

        public async Task<IEnumerable<EmployeeWithViolationsDto>> GetEmployeesAsync(string? position)
        {
            var positionEnum = string.IsNullOrEmpty(position) ? (Position?)null : Enum.Parse<Position>(position, true);
            var employees = await _personnelRepository.GetEmployeesAsync(positionEnum);

            var employeeDtos = new List<EmployeeWithViolationsDto>();
            foreach (var e in employees)
            {
                employeeDtos.Add(new EmployeeWithViolationsDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    MiddleName = e.MiddleName,
                    Position = e.Position,
                    Shifts = e.Shifts,
                    ViolationsCount = await _violationRepository.GetMonthlyViolationsCountAsync(e.Id)
                });
            }

            return employeeDtos;
        }

        public async Task<Employee?> GetEmployeeAsync(int id)
        {
            return await _personnelRepository.GetEmployeeAsync(id);
        }

        public async Task<Employee> PostEmployeeAsync(EmployeeCreateDto employeeDto)
        {
            var employee = new Employee
            {
                FirstName = employeeDto.FirstName,
                LastName = employeeDto.LastName,
                MiddleName = employeeDto.MiddleName,
                Position = employeeDto.Position
            };

            return await _personnelRepository.AddEmployeeAsync(employee);
        }

        public async Task<Employee?> PutEmployeeAsync(int id, EmployeeUpdateDto employeeDto)
        {
            var employeeToUpdate = await _personnelRepository.GetEmployeeAsync(id);

            if (employeeToUpdate == null)
                return null;

            employeeToUpdate.FirstName = employeeDto.FirstName;
            employeeToUpdate.LastName = employeeDto.LastName;
            employeeToUpdate.MiddleName = employeeDto.MiddleName;
            employeeToUpdate.Position = employeeDto.Position;

            try
            {
                return await _personnelRepository.UpdateEmployeeAsync(employeeToUpdate);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _personnelRepository.EmployeeExistsAsync(id))
                    return null;

                throw;
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            if (!await _personnelRepository.EmployeeExistsAsync(id))
                return false;

            await _personnelRepository.DeleteEmployeeAsync(id);
            return true;
        }

        public IEnumerable<string> GetPositions()
        {
            return Enum.GetNames(typeof(Position)).ToList();
        }
    }
}
