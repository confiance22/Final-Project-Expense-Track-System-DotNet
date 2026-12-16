using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackSystem.Models
{
    // Represents one row in the categories table.
    public class Category
    {
        // Primary key from the database.
        public int CategoryId { get; set; }

        // Name shown to the user. Data annotations validate the input.
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(80, ErrorMessage = "Category name is too long.")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;
    }
}
