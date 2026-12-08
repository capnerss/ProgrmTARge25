namespace TARge25Shop.Core.Dto
{
    /// Data Transfer Object for creating and updating book records across application layers.

    public class BookDto
    {
        public int? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
