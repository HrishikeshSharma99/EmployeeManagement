using EmployeeManagement.Entities;
using System.ComponentModel.DataAnnotations.Schema;
namespace EmployeeManagement.Entities
{ 
public class Project
{
    [Column("Id")]
    public int Id { get; set; }
    [Column("ProjectName")]
    public required string ProjectName { get; set; }

    public ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
}
}
