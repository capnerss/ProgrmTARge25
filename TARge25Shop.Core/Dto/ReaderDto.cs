namespace TARge25Shop.Core.Dto
{
    /// <summary>
    /// Data Transfer Object for creating and transferring reader data across application layers.
    /// </summary>
    public class ReaderDto
    {
        public int? Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
