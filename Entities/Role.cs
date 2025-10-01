using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Entities
{
    public class Role
    {
        [Column("Id")]
        public int Id { get; set; }
        [Column("Name")]
        public required string Name { get; set; }
        public required ICollection<EmployeeRole> EmployeeRoles { get; set; } = new List<EmployeeRole>();
    }
}
