using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class OrderItemsModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Order ID is required!")]
        [Column(TypeName = "int")]
        [ForeignKey(nameof(Order))]
        public int OrderId { get; set; }
        public OrderModel Order { get; set; }
        [Required(ErrorMessage = "Product Id is required!")]
        [Column(TypeName = "int")]
        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        public ProductModel Product { get; set; }
        [Required(ErrorMessage = "Quantity is required!")]
        [Column(TypeName = "int")]
        public int Quantity { get; set; }
        [Required(ErrorMessage = "Price is required!")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
    }
}
