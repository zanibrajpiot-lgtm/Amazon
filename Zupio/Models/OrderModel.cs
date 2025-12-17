using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class OrderModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "User ID is required!")]
        [Column(TypeName = "int")]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public UserModel User { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }
        [Required(ErrorMessage = "Total amount is required!")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public enum StatusList
        {
            Paid, Unpaid, Pending
        }
        [Required(ErrorMessage = "Status is required!")]
        [Column(TypeName = "varchar(20)")]
        public StatusList Status { get; set; }
    }
}
