using EmployeeManagementApi.Dtos.EmployeeDtos;

namespace EmployeeManagementApi.Repository.Interface
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeReadDto>> GetAllEmployeesAsync();
        Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id);
        Task<EmployeeReadDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto);
        Task<bool> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto);
        Task<bool> DeleteEmployeeAsync(int id);

    }
}
