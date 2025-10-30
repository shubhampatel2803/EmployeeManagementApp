using System;

namespace EmployeeManagementApp.Models
{
    public static class EmployeeExtensions
    {
        // ✅ Calculates years of experience using JoiningDate
        public static int GetYearsOfExperience(this Employee employee)
        {
            return (int)((DateTime.Now - employee.JoiningDate).TotalDays / 365);
        }
    }
}
