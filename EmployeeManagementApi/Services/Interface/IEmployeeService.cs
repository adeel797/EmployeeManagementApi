using EmployeeManagementApi.Dtos.EmployeeDtos;

namespace EmployeeManagementApi.Services.Interface
{
    public interface IEmployeeService
    {
            Task<List<EmployeeReadDto>> GetAllEmployeesAsync();
            Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id);
            Task<EmployeeReadDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto);
        Task<bool> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto);
       Task<bool> DeleteEmployeeAsync(int id);
    }
}
