using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs
{
    public class EmployeeRoleRequestDto
    {
        public required int EmployeeId { get; set; }
        public required int RoleId { get; set; }
    }

}
