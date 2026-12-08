namespace TARge25Shop.Core.Dto
{
    /// <summary>
    /// Represents the outcome of attempting to delete a book, including business-rule validation feedback.
    /// </summary>
    public class DeleteBookResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
