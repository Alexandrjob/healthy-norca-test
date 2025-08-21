using HealthyNorca.Exceptions;
using HealthyNorca.Models;
using HealthyNorca.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyNorca.Services
{
    public class CheckpointService : ICheckpointService
    {
        private readonly ICheckpointRepository _checkpointRepository;
        private readonly IViolationRepository _violationRepository;
        private readonly IPersonnelRepository _personnelRepository;

        public CheckpointService(ICheckpointRepository checkpointRepository, 
            IViolationRepository violationRepository, 
            IPersonnelRepository personnelRepository)
        {
            _checkpointRepository = checkpointRepository;
            _violationRepository = violationRepository;
            _personnelRepository = personnelRepository;
        }

        public async Task<Shift> StartShiftAsync(int employeeId)
        {
            var employee = await _personnelRepository.GetEmployeeAsync(employeeId);
            if (employee == null)
                throw new ShiftException($"Сотрудник с ID {employeeId} не найден.");

            var lastShift = employee.Shifts.LastOrDefault();
            if (lastShift != null && lastShift.EndTime == null)
                throw new ShiftException("У сотрудника есть незавершенная смена, которую необходимо сначала закрыть.");

            var newShift = new Shift
            {
                EmployeeId = employeeId,
                StartTime = DateTime.UtcNow
            };

            _checkpointRepository.AddShift(newShift);
            await _checkpointRepository.SaveChangesAsync();

            return newShift;
        }

        public async Task<Shift?> EndShiftAsync(int employeeId)
        {
            var employee = await _checkpointRepository.GetEmployeeWithShiftsAsync(employeeId);
            if (employee == null)
                throw new ShiftException($"Сотрудник с ID {employeeId} не найден.");

            var lastShift = employee.Shifts.LastOrDefault();
            if (lastShift == null || lastShift.EndTime != null)
                throw new ShiftException("У сотрудника нет открытой смены для завершения.");

            lastShift.EndTime = DateTime.UtcNow;
            lastShift.HoursWorked = (lastShift.EndTime.Value - lastShift.StartTime).TotalHours;

            CheckForViolations(employee, lastShift);

            _checkpointRepository.UpdateShift(lastShift);
            await _checkpointRepository.SaveChangesAsync();

            return lastShift;
        }

        private void CheckForViolations(Employee employee, Shift shift)
        {
            var arrivalTime = shift.StartTime.ToLocalTime().TimeOfDay;
            if (arrivalTime > new TimeSpan(9, 0, 0))
                _violationRepository.AddViolation(new Violation { EmployeeId = employee.Id, Date = shift.StartTime.Date, Description = "Опоздание" });

            if (!shift.EndTime.HasValue) return;

            var departureTime = shift.EndTime.Value.ToLocalTime().TimeOfDay;

            if (employee.Position == Position.CandleTester)
            {
                if (departureTime < new TimeSpan(21, 0, 0))
                    _violationRepository.AddViolation(new Violation { EmployeeId = employee.Id, Date = shift.EndTime.Value.Date, Description = "Ранний уход" });
            }
            else
            {
                if (departureTime < new TimeSpan(18, 0, 0))
                    _violationRepository.AddViolation(new Violation { EmployeeId = employee.Id, Date = shift.EndTime.Value.Date, Description = "Ранний уход" });
            }
        }
    }
}