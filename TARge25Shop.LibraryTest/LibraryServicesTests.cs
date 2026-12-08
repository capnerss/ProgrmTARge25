using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Dto;

namespace TARge25Shop.LibraryTest
{
    public class LibraryServicesTests : LibraryTestBase
    {
        /// X1 - Book creation: a newly added book is saved to the database and its IsAvailable flag is true.
        [Fact]
        public async Task X1_AddBookAsync_ShouldPersistBookWithIsAvailableTrue()
        {
            // Arrange
            var newBookDto = new BookDto
            {
                Title = "Tarkvara arhitektuur",
                Author = "Mart Saar",
                PublishedYear = 2024,
                // Pass false intentionally to verify that the service enforces IsAvailable = true on creation
                IsAvailable = false
            };

            // Act
            var createdBook = await Service.AddBookAsync(newBookDto);
            var persistedBook = await Context.Books.FirstOrDefaultAsync(b => b.Id == createdBook.Id);

            // Assert
            Assert.True(createdBook.Id > 0);
            Assert.True(createdBook.IsAvailable);
            Assert.NotNull(persistedBook);
            Assert.Equal("Tarkvara arhitektuur", persistedBook.Title);
            Assert.Equal("Mart Saar", persistedBook.Author);
            Assert.Equal(2024, persistedBook.PublishedYear);
            Assert.True(persistedBook.IsAvailable);
        }

        /// X2 - Query by publication year: querying year 2020 returns books A and C, and excludes book B (2010).
        [Fact]
        public async Task X2_GetBooksByYearAsync_Year2020_ShouldReturnBooksAAndC_AndExcludeBookB()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var booksFrom2020 = await Service.GetBooksByYearAsync(2020);

            // Assert
            Assert.Equal(2, booksFrom2020.Count);
            Assert.Contains(booksFrom2020, b => b.Id == seed.BookA.Id && b.Title == "Tarkvara testimine");
            Assert.Contains(booksFrom2020, b => b.Id == seed.BookC.Id && b.Title == "Veebirakendused");
            Assert.DoesNotContain(booksFrom2020, b => b.Id == seed.BookB.Id);
        }

        /// X3 - Query by title: "Andmebaaside alused" returns Book B; a non-existent title returns null.
        [Fact]
        public async Task X3_GetBookByTitleAsync_ShouldReturnMatchingBook_AndNullWhenMissing()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var foundBook = await Service.GetBookByTitleAsync("Andmebaaside alused");
            var missingBook = await Service.GetBookByTitleAsync("Olematu raamatu pealkiri");

            // Assert
            Assert.NotNull(foundBook);
            Assert.Equal(seed.BookB.Id, foundBook.Id);
            Assert.Equal("Jaan Kask", foundBook.Author);
            Assert.Null(missingBook);
        }

        /// X4 - Active loans query: finds loans where ReturnDate is null, while returned loans are excluded.
        [Fact]
        public async Task X4_GetActiveLoansAsync_ShouldIncludeActiveLoans_AndExcludeReturnedLoans()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();
            var secondLoan = await Service.BorrowBookAsync(seed.BookA.Id, seed.ReaderA.Id);
            Assert.NotNull(secondLoan);
            await Service.ReturnBookAsync(secondLoan.Id);

            // Act
            var activeLoans = await Service.GetActiveLoansAsync();

            // Assert
            Assert.Single(activeLoans);
            Assert.Equal(seed.ActiveLoan.Id, activeLoans[0].Id);
            Assert.Null(activeLoans[0].ReturnDate);
            Assert.DoesNotContain(activeLoans, l => l.Id == secondLoan.Id);
        }

        /// X5 - Updating book title: after calling UpdateBookTitleAsync, the new title is persisted in the database.
        [Fact]
        public async Task X5_UpdateBookTitleAsync_ShouldPersistNewBookTitle()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();
            const string updatedTitle = "Tarkvara testimine ja kvaliteet";

            // Act
            var updatedBook = await Service.UpdateBookTitleAsync(seed.BookA.Id, updatedTitle);
            var reloadedBook = await Service.GetBookByIdAsync(seed.BookA.Id);

            // Assert
            Assert.NotNull(updatedBook);
            Assert.Equal(updatedTitle, updatedBook.Title);
            Assert.NotNull(reloadedBook);
            Assert.Equal(updatedTitle, reloadedBook.Title);
        }

        /// X6 - Returning a book: sets ReturnDate on the loan and restores the book's IsAvailable status to true.
        [Fact]
        public async Task X6_ReturnBookAsync_ShouldSetReturnDate_AndSetBookIsAvailableTrue()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var returnedLoan = await Service.ReturnBookAsync(seed.ActiveLoan.Id);
            var reloadedBookB = await Service.GetBookByIdAsync(seed.BookB.Id);

            // Assert
            Assert.NotNull(returnedLoan);
            Assert.NotNull(returnedLoan.ReturnDate);
            Assert.NotNull(reloadedBookB);
            Assert.True(reloadedBookB.IsAvailable);
        }

        /// X7 - Adding a reader: new reader is persisted and can be retrieved via service query.
        [Fact]
        public async Task X7_AddReaderAsync_ShouldPersistReader_AndBeRetrievableByQuery()
        {
            // Arrange
            var readerDto = new ReaderDto
            {
                FullName = "Peeter Pärn",
                Email = "peeter.parn@example.test"
            };

            // Act
            var createdReader = await Service.AddReaderAsync(readerDto);
            var retrievedReader = await Service.GetReaderByIdAsync(createdReader.Id);

            // Assert
            Assert.True(createdReader.Id > 0);
            Assert.NotNull(retrievedReader);
            Assert.Equal("Peeter Pärn", retrievedReader.FullName);
            Assert.Equal("peeter.parn@example.test", retrievedReader.Email);
        }

        /// X8 (Part 1) - Deleting a book with an active loan: verifies the application's own rule rejecting deletion
        /// and keeping the borrowed book in the database.
        [Fact]
        public async Task X8a_DeleteBookAsync_WhenBookHasActiveLoan_ShouldRejectDeletion_AndKeepBook()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var deleteResult = await Service.DeleteBookAsync(seed.BookB.Id);
            var bookStillInDb = await Service.GetBookByIdAsync(seed.BookB.Id);

            // Assert
            Assert.False(deleteResult.Success);
            Assert.False(string.IsNullOrWhiteSpace(deleteResult.Message));
            Assert.NotNull(bookStillInDb);
        }

        /// X8 (Part 2) - Deleting an unlinked book: a book without any associated loans can be deleted cleanly.
        [Fact]
        public async Task X8b_DeleteBookAsync_WhenBookHasNoLoans_ShouldDeleteBookFromDatabase()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var deleteResult = await Service.DeleteBookAsync(seed.BookC.Id);
            var deletedBookLookup = await Service.GetBookByIdAsync(seed.BookC.Id);

            // Assert
            Assert.True(deleteResult.Success);
            Assert.Null(deletedBookLookup);
        }

        /// X9 - Querying loans for a single reader: with two readers and both active and returned loans,
        /// querying the first reader returns only their loans, including both active and returned states.
        [Fact]
        public async Task X9_GetLoansByReaderAsync_WithTwoReaders_ShouldReturnOnlyTargetReaderActiveAndReturnedLoans()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync(); // Reader A already has an active loan for Book B
            var readerB = await Service.AddReaderAsync(new ReaderDto
            {
                FullName = "Toomas Tamm",
                Email = "toomas.tamm@example.test"
            });

            // Create and return a second loan for Reader A so Reader A has both active and returned loans
            var readerASecondLoan = await Service.BorrowBookAsync(seed.BookA.Id, seed.ReaderA.Id);
            Assert.NotNull(readerASecondLoan);
            await Service.ReturnBookAsync(readerASecondLoan.Id);

            // Create an active loan for Reader B
            var readerBLoan = await Service.BorrowBookAsync(seed.BookC.Id, readerB.Id);
            Assert.NotNull(readerBLoan);

            // Act
            var readerALoans = await Service.GetLoansByReaderAsync(seed.ReaderA.Id);

            // Assert
            Assert.Equal(2, readerALoans.Count);
            Assert.All(readerALoans, loan => Assert.Equal(seed.ReaderA.Id, loan.ReaderId));
            Assert.Contains(readerALoans, loan => loan.Id == seed.ActiveLoan.Id && loan.ReturnDate == null);
            Assert.Contains(readerALoans, loan => loan.Id == readerASecondLoan.Id && loan.ReturnDate != null);
            Assert.DoesNotContain(readerALoans, loan => loan.ReaderId == readerB.Id);
        }

        /// X10 - Searching by author: searching for "Mari Tamm" returns Book A and does not return books by other authors.
        [Fact]
        public async Task X10_GetBooksByAuthorAsync_MariTamm_ShouldReturnOnlyBookA()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var authorBooks = await Service.GetBooksByAuthorAsync("Mari Tamm");

            // Assert
            Assert.Single(authorBooks);
            Assert.Equal(seed.BookA.Id, authorBooks[0].Id);
            Assert.Equal("Tarkvara testimine", authorBooks[0].Title);
            Assert.DoesNotContain(authorBooks, b => b.Id == seed.BookB.Id || b.Id == seed.BookC.Id);
        }

        /// X11 - Finding a reader by email: searching "kati.kask@example.test" returns Reader A;
        /// searching an unknown email returns null.
        [Fact]
        public async Task X11_GetReaderByEmailAsync_ShouldReturnMatchingReader_AndNullForUnknownEmail()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var foundReader = await Service.GetReaderByEmailAsync("kati.kask@example.test");
            var unknownReader = await Service.GetReaderByEmailAsync("unknown.reader@example.test");

            // Assert
            Assert.NotNull(foundReader);
            Assert.Equal(seed.ReaderA.Id, foundReader.Id);
            Assert.Equal("Kati Kask", foundReader.FullName);
            Assert.Null(unknownReader);
        }

        /// X12 - Loan relationships: loan's BookId and ReaderId reference the right Book and Reader IDs,
        /// and its navigation properties (loan.Book and loan.Reader) reference those exact entities.
        [Fact]
        public async Task X12_BorrowBookAsync_ShouldSetForeignKeys_AndPopulateMatchingNavigationProperties()
        {
            // Arrange
            var seed = await SeedStandardLibraryDataAsync();

            // Act
            var createdLoan = await Service.BorrowBookAsync(seed.BookA.Id, seed.ReaderA.Id);
            Assert.NotNull(createdLoan);
            var retrievedLoan = await Service.GetLoanByIdAsync(createdLoan.Id);

            // Assert
            Assert.NotNull(retrievedLoan);
            Assert.Equal(seed.BookA.Id, retrievedLoan.BookId);
            Assert.Equal(seed.ReaderA.Id, retrievedLoan.ReaderId);

            Assert.NotNull(retrievedLoan.Book);
            Assert.NotNull(retrievedLoan.Reader);
            Assert.Equal(seed.BookA.Id, retrievedLoan.Book.Id);
            Assert.Equal(seed.BookA.Title, retrievedLoan.Book.Title);
            Assert.Equal(seed.ReaderA.Id, retrievedLoan.Reader.Id);
            Assert.Equal(seed.ReaderA.FullName, retrievedLoan.Reader.FullName);
            Assert.Same(seed.BookA, retrievedLoan.Book);
            Assert.Same(seed.ReaderA, retrievedLoan.Reader);
        }
    }
}
