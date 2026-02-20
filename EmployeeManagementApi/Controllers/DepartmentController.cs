using EmployeeManagementApi.Dtos.DepartmentDtos;
using EmployeeManagementApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")] // Explicitly define return type for documentation
    public class DepartmentController(IDepartmentService departmentService) : ControllerBase
    {
        // GET: api/Department
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<DepartmentReadDto>>> GetAllDepartments()
        {
            var departments = await departmentService.GetAllDepartmentsAsync();
            return Ok(departments);
        }

        // GET: api/Department/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DepartmentReadDto>> GetDepartmentById(int id)
        {
            var department = await departmentService.GetDepartmentByIdAsync(id);

            if (department == null)
            {
                return NotFound(new { Message = $"Department with ID {id} was not found." });
            }

            return Ok(department);
        }

        // POST: api/Department
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DepartmentReadDto>> CreateDepartment([FromBody] DepartmentCreateDto departmentCreateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdDepartment = await departmentService.CreateDepartmentAsync(departmentCreateDto);

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = createdDepartment.Id },
                createdDepartment);
        }

        // PUT: api/Department/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentUpdateDto departmentUpdateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await departmentService.UpdateDepartmentAsync(id, departmentUpdateDto);

            if (!success)
            {
                return NotFound(new { Message = $"Update failed. Department with ID {id} not found." });
            }

            return NoContent();
        }

        // DELETE: api/Department/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)] // Handle DB constraint issues
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var success = await departmentService.DeleteDepartmentAsync(id);

                if (!success)
                {
                    return NotFound(new { Message = $"Delete failed. Department with ID {id} not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                // Catching specific conflicts like foreign key constraints
                return Conflict(new { Message = "Cannot delete department as it is linked to other records.", Detail = ex.Message });
            }
        }
    }
}