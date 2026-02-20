using EmployeeManagementApi.Data;
using EmployeeManagementApi.Dtos.DepartmentDtos;
using EmployeeManagementApi.Models;
using EmployeeManagementApi.Repository.Interface;
using EmployeeManagementApi.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi.Repository
{
    public class DepartmentRepository(AppDbContext context) : IDepartmentRepository
    {
        public async Task<List<DepartmentReadDto>> GetAllDepartmentsAsync()
        {
            return await context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentReadDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<DepartmentReadDto?> GetDepartmentByIdAsync(int id)
        {
            var department = await context.Departments.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
            if (department == null) return null;
            return new DepartmentReadDto
            {
                Id = department.Id,
                Name = department.Name,
                CreatedAt = department.CreatedAt
            };
        }

        public async Task<DepartmentReadDto> CreateDepartmentAsync(DepartmentCreateDto departmentCreateDto)
        {
            var newDepartment = new Department
            {
                Name = departmentCreateDto.Name,
                CreatedAt = DateTime.UtcNow // Best practice: handle timestamps server-side
            };
            await context.Departments.AddAsync(newDepartment);
            await context.SaveChangesAsync();
            return new DepartmentReadDto
            {
                Id = newDepartment.Id,
                Name = newDepartment.Name,
                CreatedAt = newDepartment.CreatedAt
            };
        }

        public async Task<bool> UpdateDepartmentAsync(int id, DepartmentUpdateDto departmentUpdateDto)
        {
            var existingDepartment = await context.Departments.FindAsync(id);
            if (existingDepartment == null) return false;
            existingDepartment.Name = departmentUpdateDto.Name;
            // CreatedAt should not change on update
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = await context.Departments.FindAsync(id);
            if (department == null) return false;
            context.Departments.Remove(department);
            return await context.SaveChangesAsync() > 0;
        }
    }
}

