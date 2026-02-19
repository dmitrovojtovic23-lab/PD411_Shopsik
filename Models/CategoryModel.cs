using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace PD411_Shop.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public List<ProductModel> Products { get; set; } = new List<ProductModel>();
    }
}
