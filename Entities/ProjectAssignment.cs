using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Entities
{
    public class ProjectAssignment
    {
        [Column("Id")]
        public int Id { get; set; }
        [Column("EmployeeId")]
        public int EmployeeId { get; set; }
        [Column("Employee")]
        public  Employee Employee { get; set; } = null!;
        [Column("ProjectId")]
        public int ProjectId { get; set; }
        public  Project Project { get; set; } = null!;
        [Column("AssignedDate")]
        public DateTime AssignedDate { get; set; }
    }
}
