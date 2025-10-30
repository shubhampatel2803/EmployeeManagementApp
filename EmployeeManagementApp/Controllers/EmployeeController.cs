using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApp.Models;
using System.Collections.Generic;
using System;

namespace EmployeeManagementApp.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            // Sample employee data
            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "John", LastName = "Doe", Designation = "Manager", JoiningDate = new DateTime(2015, 5, 1), Salary = 75000 },
                new Employee { Id = 2, FirstName = "Sarah", LastName = "Lee", Designation = "Clerk", JoiningDate = new DateTime(2018, 3, 15), Salary = 45000 },
                new Employee { Id = 3, FirstName = "Raj", LastName = "Patel", Designation = "Developer", JoiningDate = new DateTime(2020, 6, 10), Salary = 55000 },
                new Employee { Id = 4, FirstName = "Priya", LastName = "Sharma", Designation = "Analyst", JoiningDate = new DateTime(2019, 9, 20), Salary = 60000 },
                new Employee { Id = 5, FirstName = "Amit", LastName = "Kumar", Designation = "Tester", JoiningDate = new DateTime(2021, 2, 5), Salary = 48000 },
                new Employee { Id = 6, FirstName = "Meera", LastName = "Joshi", Designation = "HR", JoiningDate = new DateTime(2017, 11, 12), Salary = 65000 },
                new Employee { Id = 7, FirstName = "Vikas", LastName = "Singh", Designation = "Manager", JoiningDate = new DateTime(2014, 8, 18), Salary = 82000 },
                new Employee { Id = 8, FirstName = "Anjali", LastName = "Desai", Designation = "Clerk", JoiningDate = new DateTime(2022, 4, 10), Salary = 42000 },
                new Employee { Id = 9, FirstName = "Rahul", LastName = "Mehta", Designation = "Developer", JoiningDate = new DateTime(2016, 12, 25), Salary = 58000 },
                new Employee { Id = 10, FirstName = "Kiran", LastName = "Bose", Designation = "Support", JoiningDate = new DateTime(2019, 1, 8), Salary = 50000 }
            };

            return View(employees);
        }
    }
}
