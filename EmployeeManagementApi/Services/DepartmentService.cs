using EmployeeManagementApi.Dtos.DepartmentDtos;
using EmployeeManagementApi.Repository.Interface;
using EmployeeManagementApi.Services.Interface;

namespace EmployeeManagementApi.Services
{
    public class DepartmentService(
        IDepartmentRepository departmentRepository,
        ILogger<DepartmentService> logger) : IDepartmentService
    {
        public async Task<List<DepartmentReadDto>> GetAllDepartmentsAsync()
        {
            try
            {
                return await departmentRepository.GetAllDepartmentsAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while fetching all departments.");
                throw; // Rethrow to be handled by Global Exception Middleware
            }
        }

        public async Task<DepartmentReadDto?> GetDepartmentByIdAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("Invalid Department ID.");
            return await departmentRepository.GetDepartmentByIdAsync(id);
        }

        public async Task<DepartmentReadDto> CreateDepartmentAsync(DepartmentCreateDto departmentCreateDto)
        {
            if (string.IsNullOrWhiteSpace(departmentCreateDto.Name))
                throw new ArgumentException("Department name is required.");
            try
            {
                return await departmentRepository.CreateDepartmentAsync(departmentCreateDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating department: {Name}", departmentCreateDto.Name);
                throw;
            }
        }

        public async Task<bool> UpdateDepartmentAsync(int id, DepartmentUpdateDto departmentUpdateDto)
        {
            try
            {
                return await departmentRepository.UpdateDepartmentAsync(id, departmentUpdateDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating department ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            try
            {
                return await departmentRepository.DeleteDepartmentAsync(id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting department ID: {Id}. Check for foreign key constraints.", id);
                throw;
            }
        }
    }
}