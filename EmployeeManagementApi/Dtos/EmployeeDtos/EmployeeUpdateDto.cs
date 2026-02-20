namespace EmployeeManagementApi.Dtos.EmployeeDtos
{
    public class EmployeeUpdateDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }
    }
}
