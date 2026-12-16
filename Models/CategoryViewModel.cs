namespace ExpenseTrackSystem.Models
{
    // View model for the Category page.
    public class CategoryViewModel
    {
        public Category Category { get; set; } = new Category(); // form values

        public List<Category> Categories { get; set; } = new List<Category>(); // table rows

        public bool IsEdit { get; set; } // true when editing an existing category
    }
}
