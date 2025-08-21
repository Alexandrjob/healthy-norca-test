using HealthyNorca.Exceptions;
using HealthyNorca.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HealthyNorca.Controllers
{
    /// <summary>
    /// Управляет приходом и уходом сотрудников (отметками на КПП).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CheckpointController : ControllerBase
    {
        private readonly ICheckpointService _checkpointService;

        public CheckpointController(ICheckpointService checkpointService)
        {
            _checkpointService = checkpointService;
        }

        /// <summary>
        /// Начинает новую рабочую смену для сотрудника. Время начала устанавливается сервером.
        /// </summary>
        /// <param name="employeeId">ID сотрудника, начинающего смену.</param>
        /// <returns>Сообщение с подтверждением.</returns>
        [HttpPost("StartShift")]
        public async Task<IActionResult> StartShift(int employeeId)
        {
            try
            {
                var shift = await _checkpointService.StartShiftAsync(employeeId);
                return Ok(new { message = "Смена успешно начата.", shift });
            }
            catch (ShiftException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Завершает текущую смену для сотрудника. Время окончания устанавливается сервером.
        /// </summary>
        /// <param name="employeeId">ID сотрудника, завершающего смену.</param>
        /// <returns>Сообщение с подтверждением.</returns>
        [HttpPost("EndShift")]
        public async Task<IActionResult> EndShift(int employeeId)
        {
            try
            {
                var shift = await _checkpointService.EndShiftAsync(employeeId);
                return Ok(new { message = "Смена успешно завершена.", shift });
            }
            catch (ShiftException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
