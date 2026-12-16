namespace ExpenseTrackSystem.Models
{
    // Holds the form data, the list and the dropdown options for the Expense page.
    public class ExpenseViewModel
    {
        public Expense Expense { get; set; } = new Expense();
        public List<Expense> Expenses { get; set; } = new List<Expense>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public bool IsEdit { get; set; }
    }
}
