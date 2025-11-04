using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MockInterview1.Dtos;
using MockInterview1.Services.IServices;

namespace MockInterview1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("{id}/GetById")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);

        }

        [HttpPost("Add")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeCreateDto employeeCreateDto)
        {
            var createdEmployee = await _employeeService.CreateEmployeeAsync(employeeCreateDto);
            return Ok();
        }


        [HttpPut("{id}/Update")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeUpdateDto employeeUpdateDto)
        {
            var updatedEmployee = await _employeeService.UpdateEmployeeAsync(id, employeeUpdateDto);
            if (updatedEmployee == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpDelete("{id}/Delete")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
