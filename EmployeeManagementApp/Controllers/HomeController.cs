using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace EmployeeManagementApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Cookie: store last login
            Response.Cookies.Append("LastLogin", DateTime.Now.ToString());

            // Session: store employee ID
            HttpContext.Session.SetString("EmployeeID", "EMP1001");

            // Pass current time to view for greetings
            ViewBag.Time = DateTime.Now;
            return View();
        }

        public IActionResult Welcome()
        {
            ViewBag.LastLogin = Request.Cookies["LastLogin"];
            ViewBag.EmployeeID = HttpContext.Session.GetString("EmployeeID");
            return View();
        }

        public IActionResult MyView()
        {
            ViewBag.CompanyOverview = "Our company values innovation, teamwork, and excellence.";
            return View();
        }
    }
}
