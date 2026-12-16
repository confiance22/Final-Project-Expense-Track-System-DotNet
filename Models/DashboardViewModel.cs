namespace ExpenseTrackSystem.Models
{
    // View model used by the home dashboard.
    public class DashboardViewModel
    {
        public int TotalExpenses { get; set; } // number of expenses
        public decimal TotalAmount { get; set; } // sum of all amounts
        public int TotalCategories { get; set; } // number of categories
        public List<Expense> RecentExpenses { get; set; } = new List<Expense>(); // latest 5 expenses
    }
}
