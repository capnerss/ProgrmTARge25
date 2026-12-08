namespace TARge25Shop.Core.Domain
{
    /// <summary>
    /// Represents a book loan linking a <see cref="Domain.Book"/> and a <see cref="Domain.Reader"/>.
    /// </summary>
    public class Loan
    {
        // Unique identifier for the loan record (Primary Key)
        public int Id { get; set; }

        // Foreign key referencing the borrowed Book
        public int BookId { get; set; }

        // Foreign key referencing the borrowing Reader
        public int ReaderId { get; set; }

        // Date and time when the book was borrowed
        public DateTime LoanDate { get; set; }

        // Nullable date and time when the book was returned (null if the loan is still active)
        public DateTime? ReturnDate { get; set; }

        // Navigation property to the borrowed Book
        public Book? Book { get; set; }

        // Navigation property to the borrowing Reader
        public Reader? Reader { get; set; }
    }
}
