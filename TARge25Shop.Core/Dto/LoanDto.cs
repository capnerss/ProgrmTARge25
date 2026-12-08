namespace TARge25Shop.Core.Dto
{
    /// <summary>
    /// Data Transfer Object for transferring book loan information across application layers.
    /// </summary>
    public class LoanDto
    {
        public int? Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? BookTitle { get; set; }
        public string? ReaderFullName { get; set; }
    }
}
