namespace TARge25Shop.Models.Library
{
    /// View model for confirming book deletion and displaying related loan constraints.
    public class BookDeleteViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; }
        public bool HasActiveLoan { get; set; }
        public int TotalLoansCount { get; set; }
    }
}
