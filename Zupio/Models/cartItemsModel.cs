using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class CartItemsModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Cart Id is required!")]
        [Column(TypeName = "int")]
        [ForeignKey(nameof(CartId))]
        public int CartId { get; set; }
        public CartModel Cart { get; set; }
        [Required(ErrorMessage = "Product Id is required!")]
        [Column(TypeName = "int")]
        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        public ProductModel Product { get; set; }
        [Required(ErrorMessage = "Quantity is required!")]
        [Column(TypeName = "int")]
        public int Quantity { get; set; }
    }
}
