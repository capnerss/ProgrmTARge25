using System.ComponentModel.DataAnnotations;

namespace TARge25Shop.Models.Library
{
    /// View model for modifying the title of an existing book.
    public class BookEditTitleViewModel
    {
        public int Id { get; set; }

        public string CurrentTitle { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Palun sisesta uus pealkiri.")]
        [StringLength(250, ErrorMessage = "Pealkiri võib olla kuni 250 tähemärki.")]
        [Display(Name = "Uus pealkiri")]
        public string NewTitle { get; set; } = string.Empty;
    }
}
