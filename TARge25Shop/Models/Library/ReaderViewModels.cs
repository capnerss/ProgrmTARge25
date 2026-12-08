using System.ComponentModel.DataAnnotations;

namespace TARge25Shop.Models.Library
{
    /// View model representing a single reader row in the readers table.
    public class ReaderListItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int ActiveLoansCount { get; set; }
        public int TotalLoansCount { get; set; }
    }

    /// View model for listing and searching readers by email address.
    public class ReaderListViewModel
    {
        public string? SearchEmail { get; set; }
        public List<ReaderListItemViewModel> Readers { get; set; } = new();
    }

    /// View model for registering a new library reader.
    public class ReaderCreateViewModel
    {
        [Required(ErrorMessage = "Palun sisesta lugeja nimi.")]
        [StringLength(200, ErrorMessage = "Lugeja nimi võib olla kuni 200 tähemärki.")]
        [Display(Name = "Täisnimi")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Palun sisesta e-posti aadress.")]
        [EmailAddress(ErrorMessage = "Palun sisesta korrektne e-posti aadress.")]
        [StringLength(250, ErrorMessage = "E-posti aadress võib olla kuni 250 tähemärki.")]
        [Display(Name = "E-posti aadress")]
        public string Email { get; set; } = string.Empty;
    }
}
