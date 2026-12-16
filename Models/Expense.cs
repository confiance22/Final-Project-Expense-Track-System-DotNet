using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackSystem.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }

        // Links the expense to a category. Range(1,...) rejects the empty "0" value.
        [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(120, ErrorMessage = "Title is too long.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, 99999999.99, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Expense date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Expense Date")]
        public DateTime ExpenseDate { get; set; } = DateTime.Today;

        [StringLength(255, ErrorMessage = "Notes are too long.")]
        public string Notes { get; set; } = string.Empty;

        // Filled from the joined categories table for display.
        public string CategoryName { get; set; } = string.Empty;
    }
}
