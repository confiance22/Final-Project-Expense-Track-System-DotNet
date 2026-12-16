using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackSystem.Models
{
    // Represents one row in the expenses table.
    public class Expense
    {
        // Primary key from the database.
        public int ExpenseId { get; set; }

        // Foreign key that links the expense to a category.
        [Required(ErrorMessage = "Please select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Short title of the expense.
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(120, ErrorMessage = "Title is too long.")]
        public string Title { get; set; } = string.Empty;

        // Money spent. The range keeps the amount above zero.
        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, 99999999.99, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        // Date of the expense.
        [Required(ErrorMessage = "Expense date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Expense Date")]
        public DateTime ExpenseDate { get; set; } = DateTime.Today;

        // Optional extra notes.
        [StringLength(255, ErrorMessage = "Notes are too long.")]
        public string Notes { get; set; } = string.Empty;

        // Used for showing the category name in the list.
        public string CategoryName { get; set; } = string.Empty;
    }
}
