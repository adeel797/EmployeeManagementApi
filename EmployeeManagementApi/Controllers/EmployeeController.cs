using EmployeeManagementApi.Dtos.EmployeeDtos;
using EmployeeManagementApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        // GET: api/Employee
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<EmployeeReadDto>>> GetAllEmployee()
        {
            var employee = await employeeService.GetAllEmployeesAsync();
            return Ok(employee);
        }
        // GET: api/Employee/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeReadDto>> GetEmployeeById(int id)
        {
            var employee = await employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new { Message = $"Employee with ID {id} was not found." });
            }

            return Ok(employee);
        }

        // POST: api/Employee
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmployeeReadDto>> CreateEmployee([FromBody] EmployeeCreateDto employeeCreateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdEmployee = await employeeService.CreateEmployeeAsync(employeeCreateDto);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = createdEmployee.Id },
                createdEmployee);
        }

        // PUT: api/Employee/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeUpdateDto employeeUpdateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await employeeService.UpdateEmployeeAsync(id, employeeUpdateDto);

            if (!success)
            {
                return NotFound(new { Message = $"Update failed. Employee with ID {id} not found." });
            }

            return NoContent();
        }

        // DELETE: api/Employee/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)] // Handle DB constraint issues
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var success = await employeeService.DeleteEmployeeAsync(id);

                if (!success)
                {
                    return NotFound(new { Message = $"Delete failed. Employee with ID {id} not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                // Catching specific conflicts like foreign key constraints
                return Conflict(new { Message = "Cannot delete Employee as it is linked to other records.", Detail = ex.Message });
            }
        }
    }
}
