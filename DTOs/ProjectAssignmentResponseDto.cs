namespace EmployeeManagement.DTOs
{
    public class ProjectAssignmentResponseDto
    {
        public int Id { get; set; }
        public required string EmployeeName { get; set; }
        public required string ProjectName { get; set; }
        public DateTime AssignedDate { get; set; }
    }
}
