using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIEmp.Repository;
using WebAPIEmp.Models;
using Microsoft.IdentityModel.Tokens;

namespace WebAPIEmp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IEmployeeRepository repo, ILogger<EmployeeController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            _logger.LogInformation("Fetching all employees");
            return Ok(_repo.GetAll());
        }

        [HttpPost]
        public IActionResult Post(Employee emp)
        { 
            _logger.LogInformation("Adding a new employee: {EmployeeName}", emp.Name);
            _repo.Add(emp);
            return Ok();

         }

        [HttpPut]
        public IActionResult Update(Employee emp)
        {
                _logger.LogInformation("Updating employee with ID: {EmployeeId}", emp.Id);
            _repo.Update(emp);
            return Ok();
        }

        [HttpDelete]
        public IActionResult Delete(int id) { 
          _logger.LogInformation("Deleting employee with ID: {EmployeeId}", id);

            _repo.Delete(id);
            return Ok();

        }

    }
}
