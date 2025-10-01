namespace EmployeeManagement.DTOs
{
    public class EmployeeRequestDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required int DepartmentId { get; set; }
        public EmployeeContactRequestDto Contact { get; set; } = null!;

    }
    public class EmployeeContactRequestDto
    {
        public required string Email { get; set; }
        public string Address { get; set; } = null!;
        public string PhoneNo { get; set; } = null!;
        public required int EmployeeId { get; set; }
    }

}
