namespace EmployeeManagement.DTOs
{
    public class CustomerRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public required int DepartmentId { get; set; }
        public string Email { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNO { get; set; } = null!;
    }
}
