using System.ComponentModel.DataAnnotations;

namespace TARge25Shop.Models.Library
{
    /// View model for registering a new book in the library catalog.
    public class BookCreateViewModel
    {
        [Required(ErrorMessage = "Palun sisesta raamatu pealkiri.")]
        [StringLength(250, ErrorMessage = "Pealkiri võib olla kuni 250 tähemärki.")]
        [Display(Name = "Pealkiri")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Palun sisesta raamatu autor.")]
        [StringLength(200, ErrorMessage = "Autori nimi võib olla kuni 200 tähemärki.")]
        [Display(Name = "Autor")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Palun sisesta ilmumisaasta.")]
        [Range(1000, 2100, ErrorMessage = "Ilmumisaasta peab jääma vahemikku 1000–2100.")]
        [Display(Name = "Ilmumisaasta")]
        public int PublishedYear { get; set; } = DateTime.Now.Year;
    }
}
