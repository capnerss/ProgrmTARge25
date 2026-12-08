using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TARge25Shop.Models.Library
{
    /// View model representing a single loan record in the loans view.
    public class LoanListItemViewModel
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookAuthor { get; set; } = string.Empty;
        public int ReaderId { get; set; }
        public string ReaderFullName { get; set; } = string.Empty;
        public string ReaderEmail { get; set; } = string.Empty;
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }

    /// View model for listing loans with reader filtering and active-loan filtering.
    public class LoanListViewModel
    {
        public int? SelectedReaderId { get; set; }
        public string? SelectedReaderName { get; set; }
        public bool OnlyActive { get; set; }
        public List<SelectListItem> ReaderOptions { get; set; } = new();
        public List<LoanListItemViewModel> Loans { get; set; } = new();
    }

    /// View model for issuing a new book loan to a reader.
    public class LoanCreateViewModel
    {
        [Required(ErrorMessage = "Palun vali laenutatav raamat.")]
        [Range(1, int.MaxValue, ErrorMessage = "Palun vali laenutatav raamat.")]
        [Display(Name = "Raamat")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Palun vali lugeja.")]
        [Range(1, int.MaxValue, ErrorMessage = "Palun vali lugeja.")]
        [Display(Name = "Lugeja")]
        public int ReaderId { get; set; }

        public List<SelectListItem> AvailableBooks { get; set; } = new();
        public List<SelectListItem> Readers { get; set; } = new();
    }
}
