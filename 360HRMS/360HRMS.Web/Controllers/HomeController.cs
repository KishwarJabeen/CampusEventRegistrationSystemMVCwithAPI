using System.Diagnostics;
using _360HRMS.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace _360HRMS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Employee> employees = new List<Employee>();

            //employees.Add(new Employee
            //{
            //    EmployeeId = 1,
            //    FullName = "Kishwar Jabeen",
            //    Email = "kishwar@gmail.com",
            //    Department = "Software Development",
            //    Salary = 90000
            //});



            return View(employees);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
