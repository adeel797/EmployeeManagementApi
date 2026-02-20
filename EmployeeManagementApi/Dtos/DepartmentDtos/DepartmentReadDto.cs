namespace EmployeeManagementApi.Dtos.DepartmentDtos
{
    public class DepartmentReadDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
