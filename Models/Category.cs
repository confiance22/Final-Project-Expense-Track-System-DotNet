using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackSystem.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(80, ErrorMessage = "Category name is too long.")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;
    }
}
