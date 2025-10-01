namespace EmployeeManagement.DTOs
{
    public class ProjectAssignmentRequestDto
    {
        public required int EmployeeId { get; set; }
        public required int ProjectId { get; set; }
        public required DateTime AssignedDate { get; set; }
    }
}
