using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace EmployeeManagement.Entities
{
    public class EmployeeContacts
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("Email")]
        public required string Email { get; set; }
        [Column("Address")]
        public string Address { get; set; } = null!;
        [Column("PhoneNo")]
        public string PhoneNo { get; set; } = null!;
        [Column("EmployeeId")]
        public int EmployeeId { get; set; }
        public Employee Employee{ get; set; } = null!;
    }
}
