namespace ExpenseTrackSystem.Models
{
    public class ExpenseViewModel
    {
        public Expense Expense { get; set; } = new Expense();

        public List<Expense> Expenses { get; set; } = new List<Expense>();

        public List<Category> Categories { get; set; } = new List<Category>();

        public bool IsEdit { get; set; }
    }
}
