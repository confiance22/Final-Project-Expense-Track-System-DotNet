namespace ExpenseTrackSystem.Models
{
    // This view model is passed to the Expense page.
    // It holds the form data and the list to display.
    public class ExpenseViewModel
    {
        public Expense Expense { get; set; } = new Expense(); // form values

        public List<Expense> Expenses { get; set; } = new List<Expense>(); // table rows

        public List<Category> Categories { get; set; } = new List<Category>(); // dropdown options

        public bool IsEdit { get; set; } // true when editing an existing expense
    }
}
