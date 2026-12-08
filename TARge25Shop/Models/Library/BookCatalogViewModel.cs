namespace TARge25Shop.Models.Library
{
    /// View model representing a single book row in the catalog or borrowed-books list.
    public class BookListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; }
        public int? ActiveLoanId { get; set; }
        public string? ActiveBorrowerName { get; set; }
        public DateTime? ActiveLoanDate { get; set; }
        public int TotalLoansCount { get; set; }
    }

    /// View model for the main book catalog page with LINQ search and filter criteria.
    public class BookCatalogViewModel
    {
        public string? SearchTitle { get; set; }
        public string? SearchAuthor { get; set; }
        public int? SearchYear { get; set; }
        public bool OnlyBorrowed { get; set; }
        public List<BookListItemViewModel> Books { get; set; } = new();
    }
}
