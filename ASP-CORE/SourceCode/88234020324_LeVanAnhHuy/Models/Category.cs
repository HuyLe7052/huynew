using System.ComponentModel.DataAnnotations;

namespace _88234020324_LeVanAnhHuy.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100)]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
