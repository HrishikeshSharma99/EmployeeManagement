using EmployeeManagement.Entities;
using System.ComponentModel.DataAnnotations.Schema;
namespace EmployeeManagement.Entities
{ 
public class EmployeeRole
{
    [Column("Id")]
    public int Id { get; set; }
    [Column("EmployeeId")]
    public int EmployeeId { get; set; }
    [Column("RoleId")]
    public int RoleId { get; set; }
    public Employee Employee { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
}
