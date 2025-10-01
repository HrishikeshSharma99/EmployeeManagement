using EmployeeManagement.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Entities
{

public class Department
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; } = null!;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
}
