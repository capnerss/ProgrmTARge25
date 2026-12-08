using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;

namespace TARge25Shop.Core.ServiceInterface
{
    /// Isolating all database communication from the presentation layer.
    public interface ILibraryServices
    {
        // Book operations
        Task<Book> AddBookAsync(BookDto dto);
        Task<List<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<List<Book>> GetBooksByYearAsync(int publishedYear);
        Task<Book?> GetBookByTitleAsync(string title);
        Task<List<Book>> SearchBooksByTitleAsync(string titleQuery);
        Task<List<Book>> GetBooksByAuthorAsync(string author);
        Task<List<Book>> GetBorrowedBooksAsync();
        Task<Book?> UpdateBookTitleAsync(int bookId, string newTitle);
        Task<DeleteBookResultDto> DeleteBookAsync(int bookId);

        // Reader operations
        Task<Reader> AddReaderAsync(ReaderDto dto);
        Task<List<Reader>> GetAllReadersAsync();
        Task<Reader?> GetReaderByIdAsync(int id);
        Task<Reader?> GetReaderByEmailAsync(string email);

        // Loan operations
        Task<Loan?> BorrowBookAsync(int bookId, int readerId);
        Task<Loan?> ReturnBookAsync(int loanId);
        Task<List<Loan>> GetAllLoansAsync();
        Task<List<Loan>> GetActiveLoansAsync();
        Task<List<Loan>> GetLoansByReaderAsync(int readerId);
        Task<Loan?> GetLoanByIdAsync(int loanId);
    }
}
