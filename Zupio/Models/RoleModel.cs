using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class RoleModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Role Name is required!")]
        [Column(TypeName = "varchar(50)")]
        public string RoleName { get; set; }
    }
}
