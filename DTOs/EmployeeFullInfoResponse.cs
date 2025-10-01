namespace EmployeeManagement.DTOs
{
    public class EmployeeFullInfoResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNo { get; set; } = null!;
        public string Address { get; set; } = null!;
        public List<string> Roles { get; set; } = new();
        public List<string> Projects { get; set; } = new();
    }
}
