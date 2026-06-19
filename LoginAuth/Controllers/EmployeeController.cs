using LoginAuth.Models;
using LoginAuth.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginAuth.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetEmployees());
        }
       // [HttpPost]
        //public IActionResult CreateEmployee(Employee emp)
        //{
        //    _service.Create(emp);
        //    return Ok("Records Inserted in Db");
        //}




    }
}
