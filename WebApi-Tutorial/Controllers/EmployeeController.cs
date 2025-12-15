using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_Tutorial.BAL;
using WebApi_Tutorial.Models;

namespace WebApi_Tutorial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeBAL employeeBAL;
        public EmployeeController()
        {
            employeeBAL = new EmployeeBAL();
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(employeeBAL.GetAllEmployees());
        }
        [HttpPost]
        public IActionResult Add(EmployeeDetails employeeDetails)
        {
            return Ok(employeeBAL.AddEmployee(employeeDetails));
        }
        [HttpPut]

        public IActionResult Update(EmployeeDetails employeeDetails)
        {
            return Ok(employeeBAL.UpdateEmployee(employeeDetails));
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            return Ok(employeeBAL.GetEmployeeById(id));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            return Ok(employeeBAL.DeleteEmployee(id));
        }
    }
}
