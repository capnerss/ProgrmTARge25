using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Models.Library;

namespace TARge25Shop.Controllers
{
    /// Controller for the Library.
    /// Communicates through ILibraryServices.
    public class LibraryController : Controller
    {
        private readonly ILibraryServices _libraryServices;

        public LibraryController(ILibraryServices libraryServices)
        {
            _libraryServices = libraryServices;
        }


        /// Displays the book catalog with support for queries by title, author, publication year, and availability.
        [HttpGet]
        public async Task<IActionResult> Index(string? title, string? author, int? year, bool onlyBorrowed = false)
        {
            List<Book> books;

            var hasTitle = !string.IsNullOrWhiteSpace(title);
            var hasAuthor = !string.IsNullOrWhiteSpace(author);
            var hasYear = year.HasValue;

            // Execute the primary EF Core LINQ service query matching the selected filter
            if (hasYear && !hasTitle && !hasAuthor && !onlyBorrowed)
            {
                books = await _libraryServices.GetBooksByYearAsync(year!.Value);
            }
            else if (hasTitle && !hasAuthor && !hasYear && !onlyBorrowed)
            {
                books = await _libraryServices.SearchBooksByTitleAsync(title!);
            }
            else if (hasAuthor && !hasTitle && !hasYear && !onlyBorrowed)
            {
                books = await _libraryServices.GetBooksByAuthorAsync(author!);
            }
            else if (onlyBorrowed && !hasTitle && !hasAuthor && !hasYear)
            {
                books = await _libraryServices.GetBorrowedBooksAsync();
            }
            else
            {
                books = await _libraryServices.GetAllBooksAsync();

                // Apply combined filters when multiple search inputs are submitted together
                if (hasTitle)
                {
                    var normalizedTitle = title!.Trim().ToLower();
                    books = books.Where(b => b.Title.ToLower().Contains(normalizedTitle)).ToList();
                }

                if (hasAuthor)
                {
                    var normalizedAuthor = author!.Trim().ToLower();
                    books = books.Where(b => b.Author.ToLower().Contains(normalizedAuthor)).ToList();
                }

                if (hasYear)
                {
                    books = books.Where(b => b.PublishedYear == year!.Value).ToList();
                }

                if (onlyBorrowed)
                {
                    books = books.Where(b => !b.IsAvailable).ToList();
                }
            }

            var vm = new BookCatalogViewModel
            {
                SearchTitle = title,
                SearchAuthor = author,
                SearchYear = year,
                OnlyBorrowed = onlyBorrowed,
                Books = books.Select(MapToBookListItem).ToList()
            };

            return View(vm);
        }

        /// Dedicated view listing all currently borrowed books (IsAvailable == false).
        [HttpGet]
        public async Task<IActionResult> BorrowedBooks()
        {
            var borrowedBooks = await _libraryServices.GetBorrowedBooksAsync();
            var items = borrowedBooks.Select(MapToBookListItem).ToList();

            return View(items);
        }

        /// Displays the form for adding a new book to the library.
        [HttpGet]
        public IActionResult CreateBook()
        {
            return View(new BookCreateViewModel());
        }

        /// Saves a new book to the database with IsAvailable enforced as true.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBook(BookCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = new BookDto
            {
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear,
                IsAvailable = true
            };

            var created = await _libraryServices.AddBookAsync(dto);
            TempData["SuccessMessage"] = $"Raamat „{created.Title}“ on edukalt lisatud (saadaval laenutamiseks).";

            return RedirectToAction(nameof(Index));
        }


        /// Displays the form for updating an existing book's title.
        [HttpGet]
        public async Task<IActionResult> EditBookTitle(int id)
        {
            var book = await _libraryServices.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookEditTitleViewModel
            {
                Id = book.Id,
                CurrentTitle = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                NewTitle = book.Title
            };

            return View(vm);
        }

        /// Persists the updated book title.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBookTitle(BookEditTitleViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var updated = await _libraryServices.UpdateBookTitleAsync(vm.Id, vm.NewTitle);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = $"Raamatu pealkiri on muudetud: „{updated.Title}“.";
            return RedirectToAction(nameof(Index));
        }


        /// Displays the deletion confirmation screen for a book, including loan relationship warnings.
        [HttpGet]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _libraryServices.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookDeleteViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable,
                HasActiveLoan = !book.IsAvailable || book.Loans.Any(l => l.ReturnDate == null),
                TotalLoansCount = book.Loans.Count
            };

            return View(vm);
        }

        /// Executes book deletion through the service layer, respecting active/historical loan rules.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBookConfirmed(int id)
        {
            var result = await _libraryServices.DeleteBookAsync(id);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(DeleteBook), new { id });
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }


        /// Lists registered readers or searches for a specific reader by email address.
        [HttpGet]
        public async Task<IActionResult> Readers(string? email)
        {
            var readers = new List<Reader>();

            if (!string.IsNullOrWhiteSpace(email))
            {
                var matchedReader = await _libraryServices.GetReaderByEmailAsync(email);
                if (matchedReader != null)
                {
                    readers.Add(matchedReader);
                }
            }
            else
            {
                readers = await _libraryServices.GetAllReadersAsync();
            }

            var vm = new ReaderListViewModel
            {
                SearchEmail = email,
                Readers = readers.Select(r => new ReaderListItemViewModel
                {
                    Id = r.Id,
                    FullName = r.FullName,
                    Email = r.Email,
                    ActiveLoansCount = r.Loans.Count(l => l.ReturnDate == null),
                    TotalLoansCount = r.Loans.Count
                }).ToList()
            };

            return View(vm);
        }

        /// Displays the form for registering a new reader.
        [HttpGet]
        public IActionResult CreateReader()
        {
            return View(new ReaderCreateViewModel());
        }

        /// Saves a newly registered reader.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReader(ReaderCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existing = await _libraryServices.GetReaderByEmailAsync(vm.Email);
            if (existing != null)
            {
                ModelState.AddModelError(nameof(vm.Email), "Selle e-posti aadressiga lugeja on juba registreeritud.");
                return View(vm);
            }

            var reader = await _libraryServices.AddReaderAsync(new ReaderDto
            {
                FullName = vm.FullName,
                Email = vm.Email
            });

            TempData["SuccessMessage"] = $"Lugeja {reader.FullName} on edukalt lisatud.";
            return RedirectToAction(nameof(Readers));
        }

        /// Displays loans, supporting filtering by a specific reader and/or active loans only.
        [HttpGet]
        public async Task<IActionResult> Loans(int? readerId, bool onlyActive = false)
        {
            var allReaders = await _libraryServices.GetAllReadersAsync();
            List<Loan> loans;

            if (readerId.HasValue)
            {
                loans = await _libraryServices.GetLoansByReaderAsync(readerId.Value);
                if (onlyActive)
                {
                    loans = loans.Where(l => l.ReturnDate == null).ToList();
                }
            }
            else if (onlyActive)
            {
                loans = await _libraryServices.GetActiveLoansAsync();
            }
            else
            {
                loans = await _libraryServices.GetAllLoansAsync();
            }

            var selectedReader = readerId.HasValue
                ? allReaders.FirstOrDefault(r => r.Id == readerId.Value)
                : null;

            var vm = new LoanListViewModel
            {
                SelectedReaderId = readerId,
                SelectedReaderName = selectedReader?.FullName,
                OnlyActive = onlyActive,
                ReaderOptions = allReaders.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = $"{r.FullName} ({r.Email})",
                    Selected = readerId.HasValue && r.Id == readerId.Value
                }).ToList(),
                Loans = loans.Select(l => new LoanListItemViewModel
                {
                    Id = l.Id,
                    BookId = l.BookId,
                    BookTitle = l.Book?.Title ?? string.Empty,
                    BookAuthor = l.Book?.Author ?? string.Empty,
                    ReaderId = l.ReaderId,
                    ReaderFullName = l.Reader?.FullName ?? string.Empty,
                    ReaderEmail = l.Reader?.Email ?? string.Empty,
                    LoanDate = l.LoanDate,
                    ReturnDate = l.ReturnDate
                }).ToList()
            };

            return View(vm);
        }

        /// Displays the form for borrowing an available book for a registered reader.
        [HttpGet]
        public async Task<IActionResult> CreateLoan(int? bookId, int? readerId)
        {
            var vm = await BuildLoanCreateViewModelAsync(bookId, readerId);
            return View(vm);
        }


        /// Issues a new active loan for the selected book and reader.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLoan(LoanCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var reloadedVm = await BuildLoanCreateViewModelAsync(vm.BookId, vm.ReaderId);
                return View(reloadedVm);
            }

            var loan = await _libraryServices.BorrowBookAsync(vm.BookId, vm.ReaderId);
            if (loan == null)
            {
                TempData["ErrorMessage"] = "Laenutust ei saanud vormistada. Kontrolli, et valitud raamat on saadaval ja lugeja eksisteerib.";
                var reloadedVm = await BuildLoanCreateViewModelAsync(vm.BookId, vm.ReaderId);
                return View(reloadedVm);
            }

            TempData["SuccessMessage"] = $"Raamat „{loan.Book?.Title}“ on välja laenutatud lugejale {loan.Reader?.FullName}.";
            return RedirectToAction(nameof(Loans));
        }

        /// Marks an active loan as returned, saving ReturnDate and restoring Book.IsAvailable to true.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int loanId, string? returnTo)
        {
            var loan = await _libraryServices.ReturnBookAsync(loanId);
            if (loan == null)
            {
                TempData["ErrorMessage"] = "Laenutust ei leitud.";
            }
            else
            {
                TempData["SuccessMessage"] = $"Raamat „{loan.Book?.Title}“ on märgitud tagastatuks ({loan.ReturnDate:yyyy-MM-dd HH:mm}).";
            }

            if (string.Equals(returnTo, "BorrowedBooks", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction(nameof(BorrowedBooks));
            }

            if (string.Equals(returnTo, "Index", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Loans));
        }

        private static BookListItemViewModel MapToBookListItem(Book book)
        {
            var activeLoan = book.Loans.FirstOrDefault(l => l.ReturnDate == null);

            return new BookListItemViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable,
                ActiveLoanId = activeLoan?.Id,
                ActiveBorrowerName = activeLoan?.Reader?.FullName,
                ActiveLoanDate = activeLoan?.LoanDate,
                TotalLoansCount = book.Loans.Count
            };
        }

        private async Task<LoanCreateViewModel> BuildLoanCreateViewModelAsync(int? selectedBookId, int? selectedReaderId)
        {
            var allBooks = await _libraryServices.GetAllBooksAsync();
            var availableBooks = allBooks.Where(b => b.IsAvailable).ToList();
            var readers = await _libraryServices.GetAllReadersAsync();

            return new LoanCreateViewModel
            {
                BookId = selectedBookId ?? (availableBooks.FirstOrDefault()?.Id ?? 0),
                ReaderId = selectedReaderId ?? (readers.FirstOrDefault()?.Id ?? 0),
                AvailableBooks = availableBooks.Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Title} — {b.Author} ({b.PublishedYear})",
                    Selected = selectedBookId.HasValue && b.Id == selectedBookId.Value
                }).ToList(),
                Readers = readers.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = $"{r.FullName} ({r.Email})",
                    Selected = selectedReaderId.HasValue && r.Id == selectedReaderId.Value
                }).ToList()
            };
        }
    }
}
