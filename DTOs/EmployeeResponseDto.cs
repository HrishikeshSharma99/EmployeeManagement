namespace EmployeeManagement.DTOs
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Address { get; set; }

    }
}
