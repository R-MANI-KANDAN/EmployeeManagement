using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using EmployeeManagement.Services;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employee;
        public EmployeeController(IEmployeeService employee)
        {
            _employee = employee;
        }



        // GET: EmployeeController
        [HttpGet]
        public ActionResult Index()
        {
            List<Employee> employees = _employee.GetAllEmployees();
            return View(employees);
        }

        public IActionResult Welcome()
        {
            return Content("Welcome to our page");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            _employee.AddEmployee(employee);
            return RedirectToAction("Index");
        }

        //[HttpGet]
        //public IActionResult Delete()
        //{
        //    return View();
        //}

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _employee.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            Employee employee = _employee.GetEmployeeById(id);
            return View("Create",employee);
        }

        [HttpPost]
        public IActionResult Update(Employee employee)
        {
            _employee.UpdateEmployee(employee);
            return RedirectToAction("Index");
        }






    }
}
