namespace ExpenseTrackSystem.Models
{
    // Holds the form data and the list for the Category page.
    public class CategoryViewModel
    {
        public Category Category { get; set; } = new Category();
        public List<Category> Categories { get; set; } = new List<Category>();
        public bool IsEdit { get; set; }
    }
}
