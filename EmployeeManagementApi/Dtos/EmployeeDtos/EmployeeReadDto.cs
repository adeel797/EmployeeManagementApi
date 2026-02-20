using EmployeeManagementApi.Models;

namespace EmployeeManagementApi.Dtos.EmployeeDtos
{
    public class EmployeeReadDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int DepartmentId { get; set; }
    }
}
