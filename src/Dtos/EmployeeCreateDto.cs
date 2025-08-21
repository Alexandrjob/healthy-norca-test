using HealthyNorca.Models;
using System.ComponentModel.DataAnnotations;

namespace HealthyNorca.Dtos
{
    public class EmployeeCreateDto
    {
        [Required(ErrorMessage = "Фамилия обязательна для заполнения.")]
        [StringLength(50, ErrorMessage = "Длина фамилии не может превышать 50 символов.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения.")]
        [StringLength(50, ErrorMessage = "Длина имени не может превышать 50 символов.")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Длина отчества не может превышать 50 символов.")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Должность обязательна для заполнения.")]
        [EnumDataType(typeof(Position), ErrorMessage = "Указана неверная должность.")]
        public Position Position { get; set; }
    }
}
