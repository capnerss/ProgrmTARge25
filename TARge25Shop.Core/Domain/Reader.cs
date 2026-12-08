namespace TARge25Shop.Core.Domain
{
    /// <summary>
    /// Represents a registered library reader.
    /// Has a one-to-many relationship with <see cref="Loan"/> (one reader can have multiple loans).
    /// </summary>
    public class Reader
    {
        // Unique identifier for the reader (Primary Key)
        public int Id { get; set; }

        // Full name of the reader
        public string FullName { get; set; } = string.Empty;

        // Email address of the reader
        public string Email { get; set; } = string.Empty;

        // Navigation property: collection of book loans belonging to this reader
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
