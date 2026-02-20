using EmployeeManagementApi.Dtos.DepartmentDtos;

namespace EmployeeManagementApi.Repository.Interface
{
    public interface IDepartmentRepository
    {
        Task<List<DepartmentReadDto>> GetAllDepartmentsAsync();
        Task<DepartmentReadDto?> GetDepartmentByIdAsync(int id);
        Task<DepartmentReadDto> CreateDepartmentAsync(DepartmentCreateDto departmentCreateDto);
        Task<bool> UpdateDepartmentAsync(int id, DepartmentUpdateDto departmentUpdateDto);
        Task<bool> DeleteDepartmentAsync(int id);
    }
}