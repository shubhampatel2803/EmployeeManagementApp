using System;

namespace EmployeeManagementApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } // Nullable type
        public string LastName { get; set; } = string.Empty;

        // Computed property for full name
        public string Name => $"{FirstName} {MiddleName} {LastName}".Replace("  ", " ").Trim();

        public string Designation { get; set; } = string.Empty;

        // ✅ Use consistent property name for date of joining
        public DateTime JoiningDate { get; set; }

        // ✅ Add Salary since it's used in the view
        public decimal Salary { get; set; }
    }
}
