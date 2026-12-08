namespace TARge25Shop.Core.Domain
{
    /// <summary>
    /// Represents a book entity in the library catalog.
    /// Has a one-to-many relationship with <see cref="Loan"/> (one book can have multiple loans over time).
    /// </summary>
    public class Book
    {
        // Unique identifier for the book (Primary Key)
        public int Id { get; set; }

        // Title of the book
        public string Title { get; set; } = string.Empty;

        // Author of the book
        public string Author { get; set; } = string.Empty;

        // Year the book was published
        public int PublishedYear { get; set; }

        // Indicates whether the book is currently available for borrowing
        public bool IsAvailable { get; set; } = true;

        // Navigation property: collection of loans associated with this book
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
