using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    /// Implements all library catalog, reader, and loan operations using Entity Framework Core and LINQ.
    /// Keeps database access strictly separated from MVC controllers and views.

    public class LibraryServices : ILibraryServices
    {
        private readonly TARge25ShopContext _context;

        public LibraryServices(TARge25ShopContext context)
        {
            _context = context;
        }


        /// Adds a new book to the database. Newly added books are always marked as available (IsAvailable = true).
        public async Task<Book> AddBookAsync(BookDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException("Book title is required.", nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Author))
            {
                throw new ArgumentException("Book author is required.", nameof(dto));
            }

            var book = new Book
            {
                Title = dto.Title.Trim(),
                Author = dto.Author.Trim(),
                PublishedYear = dto.PublishedYear,
                // Availability to true for every newly registered book
                IsAvailable = true
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return book;
        }

        /// Retrieves all books ordered alphabetically by title, including loan details.
        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }


        /// Retrieves a single book by its primary key, including associated loans and readers.
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .FirstOrDefaultAsync(b => b.Id == id);
        }


        /// Finds all books published in the specified year.
        public async Task<List<Book>> GetBooksByYearAsync(int publishedYear)
        {
            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .Where(b => b.PublishedYear == publishedYear)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }


        /// Finds a single book by exact title (case-insensitive).
        /// Returns null when the title is blank or no matching book exists.

        public async Task<Book?> GetBookByTitleAsync(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return null;
            }

            var normalizedTitle = title.Trim().ToLower();

            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .FirstOrDefaultAsync(b => b.Title.ToLower() == normalizedTitle);
        }


        /// Searches books whose title contains the given text (case-insensitive) for UI filtering.
        public async Task<List<Book>> SearchBooksByTitleAsync(string titleQuery)
        {
            if (string.IsNullOrWhiteSpace(titleQuery))
            {
                return new List<Book>();
            }

            var normalizedQuery = titleQuery.Trim().ToLower();

            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .Where(b => b.Title.ToLower().Contains(normalizedQuery))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }


        /// Finds all books matching the specified author name (case-insensitive).
        public async Task<List<Book>> GetBooksByAuthorAsync(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
            {
                return new List<Book>();
            }

            var normalizedAuthor = author.Trim().ToLower();

            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .Where(b => b.Author.ToLower().Contains(normalizedAuthor))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }


        /// Finds all books currently loaned out (IsAvailable == false).
        public async Task<List<Book>> GetBorrowedBooksAsync()
        {
            return await _context.Books
                .Include(b => b.Loans)
                    .ThenInclude(l => l.Reader)
                .Where(b => !b.IsAvailable)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }


        /// Updates the title of an existing book and persists the change to the database.
        public async Task<Book?> UpdateBookTitleAsync(int bookId, string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
            {
                throw new ArgumentException("New book title cannot be empty.", nameof(newTitle));
            }

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null)
            {
                return null;
            }

            book.Title = newTitle.Trim();
            await _context.SaveChangesAsync();

            return book;
        }


        /// Deletes a book from the database after performing required relational and business-rule checks.
        public async Task<DeleteBookResultDto> DeleteBookAsync(int bookId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null)
            {
                return new DeleteBookResultDto
                {
                    Success = false,
                    Message = "Raamatut ei leitud."
                };
            }

            // Check 1: Reject deletion if the book is currently on an active loan
            var hasActiveLoan = !book.IsAvailable ||
                await _context.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnDate == null);

            if (hasActiveLoan)
            {
                return new DeleteBookResultDto
                {
                    Success = false,
                    Message = "Raamatut ei saa kustutada, kuna see on praegu välja laenutatud."
                };
            }

            // Check 2: Reject deletion if the book has historical loan records (preserves loan history & FK integrity)
            var hasLoanHistory = await _context.Loans.AnyAsync(l => l.BookId == bookId);
            if (hasLoanHistory)
            {
                return new DeleteBookResultDto
                {
                    Success = false,
                    Message = "Raamatut ei saa kustutada, kuna sellega on seotud varasemad laenutused."
                };
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return new DeleteBookResultDto
            {
                Success = true,
                Message = "Raamat on edukalt kustutatud."
            };
        }


        /// Adds a new reader to the database.
        public async Task<Reader> AddReaderAsync(ReaderDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                throw new ArgumentException("Reader full name is required.", nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("Reader email is required.", nameof(dto));
            }

            var reader = new Reader
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim()
            };

            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();

            return reader;
        }


        /// Retrieves all registered readers ordered alphabetically by full name.
        public async Task<List<Reader>> GetAllReadersAsync()
        {
            return await _context.Readers
                .Include(r => r.Loans)
                .OrderBy(r => r.FullName)
                .ToListAsync();
        }


        /// Retrieves a single reader by primary key, including their loans and borrowed books.
        public async Task<Reader?> GetReaderByIdAsync(int id)
        {
            return await _context.Readers
                .Include(r => r.Loans)
                    .ThenInclude(l => l.Book)
                .FirstOrDefaultAsync(r => r.Id == id);
        }


        /// Finds a reader by email address (case-insensitive).
        /// Returns null when the email is blank or does not match any registered reader.
        public async Task<Reader?> GetReaderByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            var normalizedEmail = email.Trim().ToLower();

            return await _context.Readers
                .Include(r => r.Loans)
                .FirstOrDefaultAsync(r => r.Email.ToLower() == normalizedEmail);
        }


        /// Creates a new active loan for an available book and marks the book as unavailable (IsAvailable = false).
        /// Returns null if the book does not exist, is already borrowed, or the reader does not exist.
        public async Task<Loan?> BorrowBookAsync(int bookId, int readerId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null || !book.IsAvailable)
            {
                return null;
            }

            var reader = await _context.Readers.FirstOrDefaultAsync(r => r.Id == readerId);
            if (reader == null)
            {
                return null;
            }

            var loan = new Loan
            {
                BookId = book.Id,
                ReaderId = reader.Id,
                LoanDate = DateTime.Now,
                ReturnDate = null,
                Book = book,
                Reader = reader
            };

            book.IsAvailable = false;
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return loan;
        }


        /// Marks an active loan as returned by recording ReturnDate and restoring Book.IsAvailable to true.
        public async Task<Loan?> ReturnBookAsync(int loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null)
            {
                return null;
            }

            if (loan.ReturnDate == null)
            {
                loan.ReturnDate = DateTime.Now;
            }

            if (loan.Book != null)
            {
                loan.Book.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            return loan;
        }


        /// Retrieves all loan records (active and returned) with associated Book and Reader entities.
        public async Task<List<Loan>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }


        /// Retrieves all active loans where ReturnDate is null.
        public async Task<List<Loan>> GetActiveLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .Where(l => l.ReturnDate == null)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }


        /// Retrieves all loans (both active and returned) belonging to a specific reader.
        public async Task<List<Loan>> GetLoansByReaderAsync(int readerId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .Where(l => l.ReaderId == readerId)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }

 
        /// Retrieves a single loan by its identifier, including navigation properties Book and Reader.
        public async Task<Loan?> GetLoanByIdAsync(int loanId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .FirstOrDefaultAsync(l => l.Id == loanId);
        }
    }
}
