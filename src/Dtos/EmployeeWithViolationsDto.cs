using HealthyNorca.Models;
using System.Collections.Generic;

namespace HealthyNorca.Dtos
{
    public class EmployeeWithViolationsDto
    {
        public int Id { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public Position Position { get; set; }
        public List<Shift> Shifts { get; set; } = new List<Shift>();
        public int ViolationsCount { get; set; }
    }
}
