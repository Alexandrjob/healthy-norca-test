using HealthyNorca.Dtos;
using HealthyNorca.Models;
using HealthyNorca.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyNorca.Controllers
{
    /// <summary>
    /// Управляет данными сотрудников.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PersonnelController : ControllerBase
    {
        private readonly IPersonnelService _personnelService;

        public PersonnelController(IPersonnelService personnelService)
        {
            _personnelService = personnelService;
        }

        /// <summary>
        /// Получает список всех сотрудников, с возможностью фильтрации по должности.
        /// </summary>
        /// <param name="position">Опционально: Фильтр по должности (например, "Manager", "Engineer").</param>
        /// <returns>Список сотрудников с количеством их нарушений за текущий месяц.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeWithViolationsDto>>> GetEmployees([FromQuery] string? position)
        {
            if (!string.IsNullOrEmpty(position) && !System.Enum.TryParse<Position>(position, true, out _))
                return BadRequest("Указана неверная должность.");
            
            var employees = await _personnelService.GetEmployeesAsync(position);
            return Ok(employees);
        }

        /// <summary>
        /// Получает конкретного сотрудника по его ID.
        /// </summary>
        /// <param name="id">ID сотрудника.</param>
        /// <returns>Данные сотрудника.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _personnelService.GetEmployeeAsync(id);
            if (employee == null)
                return NotFound($"Сотрудник с ID {id} не найден.");
            
            return Ok(employee);
        }

        /// <summary>
        /// Создает нового сотрудника.
        /// </summary>
        /// <param name="employeeDto">Данные для нового сотрудника.</param>
        /// <returns>Новый созданный сотрудник.</returns>
        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee(EmployeeCreateDto employeeDto)
        {
            var newEmployee = await _personnelService.PostEmployeeAsync(employeeDto);
            return CreatedAtAction(nameof(GetEmployee), new { id = newEmployee.Id }, newEmployee);
        }

        /// <summary>
        /// Обновляет существующего сотрудника.
        /// </summary>
        /// <param name="id">ID сотрудника для обновления.</param>
        /// <param name="employeeDto">Обновленные данные для сотрудника.</param>
        /// <returns>Обновленный сотрудник.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<Employee>> PutEmployee(int id, EmployeeUpdateDto employeeDto)
        {
            var updatedEmployee = await _personnelService.PutEmployeeAsync(id, employeeDto);
            if (updatedEmployee == null)
                return NotFound($"Сотрудник с ID {id} не найден.");
            
            return Ok(updatedEmployee);
        }

        /// <summary>
        /// Удаляет сотрудника.
        /// </summary>
        /// <param name="id">ID сотрудника для удаления.</param>
        /// <returns>Статус 204 No Content.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _personnelService.DeleteEmployeeAsync(id);
            if (!result)
                return NotFound($"Сотрудник с ID {id} не найден.");
            
            return NoContent();
        }

        /// <summary>
        /// Получает список всех доступных должностей.
        /// </summary>
        /// <returns>Список названий должностей.</returns>
        [HttpGet("Positions")]
        public ActionResult<IEnumerable<string>> GetPositions()
        {
            return Ok(_personnelService.GetPositions());
        }
    }
}