using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class UserModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Full Name is required!")]
        [Column(TypeName = "varchar(50)")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email is required!")]
        [Column(TypeName = "varchar(254)")]
        public string Email { get; set; }
        [Required]
        [Column(TypeName = "varchar(254)")]
        public string PasswordHash { get; set; }
        [Required(ErrorMessage = "Role ID is required!")]
        [DefaultValue(1)]
        [ForeignKey(nameof(Role))]
        public int RoleId { get; set; }
        public RoleModel Role { get; set; }

    }
}
