namespace EmployeeManagement.DTOs
{
    public class EmployeeUpdateRequestDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required int DepartmentId { get; set; }
        public EmployeeContactUpdateRequestDto ContactUpdate { get; set; } = null!;
      }
    public class EmployeeContactUpdateRequestDto
    {
        public required string Email { get; set; }
        public string Address { get; set; } = null!;
        public string PhoneNo { get; set; } = null!;
    }
}
