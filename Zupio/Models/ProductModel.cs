using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zupio.Models
{
    public class ProductModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required!")]
        [Column(TypeName = "varchar(50)")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Description is required!")]
        [Column(TypeName = "Text")]
        public string Description { get; set; } = null!;

        [Column(TypeName = "varchar(255)")]
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Price is required!")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // make nullable so empty selection binds to null and [Required] works
        [Required(ErrorMessage = "Category is required!")]
        [ForeignKey(nameof(Category))]
        public int? CategoryId { get; set; }

        public CategoryModel? Category { get; set; }

        [Required(ErrorMessage = "Stock is required!")]
        [Column(TypeName = "int")]
        public int Stock { get; set; }
    }
}
