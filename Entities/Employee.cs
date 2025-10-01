using EmployeeManagement.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Entities
{ 
public class Employee
{
    [Column("Id")]
    public int Id { get; set; }
    [Column("FirstName")]
    public string FirstName { get; set; } = null!;
    [Column("LastName")]
    public string LastName { get; set; } = null!;
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
    public ICollection<EmployeeRole> EmployeeRoles { get; set; } = new List<EmployeeRole>();
    public EmployeeContacts EmployeeContacts { get; set; } = null!;
    }
}
