using System;

namespace HealthyNorca.Models
{
    public class Violation
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
    }
}
