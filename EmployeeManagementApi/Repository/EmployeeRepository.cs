using EmployeeManagementApi.Data;
using EmployeeManagementApi.Dtos.EmployeeDtos;
using EmployeeManagementApi.Models;
using EmployeeManagementApi.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi.Repository
{
    public class EmployeeRepository(AppDbContext context) : IEmployeeRepository
    {
        public async Task<List<EmployeeReadDto>> GetAllEmployeesAsync()
        {
            return await context.Employees
                .AsNoTracking()
                .Select(e => new EmployeeReadDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Phone = e.Phone,
                    IsActive = e.IsActive,
                    DepartmentId = e.DepartmentId,
                    HireDate = e.HireDate
                })
                .ToListAsync();
        }

        public async Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await context.Employees.FindAsync(id);
            if (employee == null)
                return null;
            return new EmployeeReadDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                IsActive = employee.IsActive,
                DepartmentId = employee.DepartmentId,
                HireDate = employee.HireDate
            };
        }

        public  async Task<EmployeeReadDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto)
        {
            var department = await context.Departments.FindAsync(employeeCreateDto.DepartmentId);
            if (department == null)
            {
                throw new InvalidOperationException($"Department with Id {employeeCreateDto.DepartmentId} does not exist.");
            }
            var newEmployee = new Employee
            {
                Name = employeeCreateDto.Name,
                Email = employeeCreateDto.Email,
                Phone = employeeCreateDto.Phone,
                IsActive = employeeCreateDto.IsActive,
                DepartmentId = employeeCreateDto.DepartmentId,
                HireDate = DateTime.UtcNow // Best practice: handle timestamps server-side
            };
            await context.Employees.AddAsync(newEmployee);
            await context.SaveChangesAsync();
            return new EmployeeReadDto
            {
                Id = newEmployee.Id,
                Name = newEmployee.Name,
                Email = newEmployee.Email,
                Phone = newEmployee.Phone,
                IsActive = newEmployee.IsActive,
                DepartmentId = newEmployee.DepartmentId,
                HireDate = newEmployee.HireDate
            };
        }

        public async Task<bool> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto)
        {

            var existingEmployee = await context.Employees.FindAsync(id);
            if (existingEmployee == null)
                return false;
            existingEmployee.Name = employeeUpdateDto.Name;
            existingEmployee.Email = employeeUpdateDto.Email;
            existingEmployee.Phone = employeeUpdateDto.Phone;
            existingEmployee.IsActive = employeeUpdateDto.IsActive;
           
            var department = await context.Departments.FindAsync(employeeUpdateDto.DepartmentId);
            if (department == null)
            {
                throw new InvalidOperationException($"Department with Id {employeeUpdateDto.DepartmentId} does not exist.");
            }
            else
            {
                existingEmployee.DepartmentId = employeeUpdateDto.DepartmentId;
            }
            // HireDate should not change on update
            await context.SaveChangesAsync();
            return true;
        }

            public async Task<bool> DeleteEmployeeAsync(int id)
            {
                var employee = await context.Employees.FindAsync(id);
                if (employee == null)
                    return false;
                context.Employees.Remove(employee);
                await context.SaveChangesAsync();
                return true;
        }

    }
}
