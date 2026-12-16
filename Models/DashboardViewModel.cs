namespace ExpenseTrackSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalExpenses { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalCategories { get; set; }
        public List<Expense> RecentExpenses { get; set; } = new List<Expense>();
    }
}
