using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class CartModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "User is required!")]
        [Column(TypeName = "int")]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public UserModel User { get; set; }
        public List<CartItemsModel> CartItems { get; set; }
    }
}
