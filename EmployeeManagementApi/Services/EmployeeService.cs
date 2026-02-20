using EmployeeManagementApi.Dtos.EmployeeDtos;
using EmployeeManagementApi.Repository.Interface;
using EmployeeManagementApi.Services.Interface;

namespace EmployeeManagementApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            ILogger<EmployeeService> logger)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
        }

        public async Task<List<EmployeeReadDto>> GetAllEmployeesAsync()
        {
            try
            {
                return await _employeeRepository.GetAllEmployeesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all employees.");
                throw; // Handled by Global Exception Middleware
            }
        }

        public async Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id)
        {
            try
            {
                return await _employeeRepository.GetEmployeeByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching employee with ID {Id}.", id);
                throw;
            }
        }

        public async Task<EmployeeReadDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto)
        {
            if (string.IsNullOrWhiteSpace(employeeCreateDto.Name))
                throw new ArgumentException("Employee name is required.");

            try
            {
                return await _employeeRepository.CreateEmployeeAsync(employeeCreateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee: {Name}", employeeCreateDto.Name);
                throw;
            }
        }

        public async Task<bool> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto)
        {
            try
            {
                return await _employeeRepository.UpdateEmployeeAsync(id, employeeUpdateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee with ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                return await _employeeRepository.DeleteEmployeeAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee with ID: {Id}. Check for foreign key constraints.", id);
                throw;
            }
        }
    }
}
