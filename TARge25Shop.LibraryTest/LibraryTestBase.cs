using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.LibraryTest
{

    /// Base fixture class for Library Information System xUnit tests.
    public abstract class LibraryTestBase : IDisposable
    {
        protected TARge25ShopContext Context { get; }
        protected ILibraryServices Service { get; }

        protected LibraryTestBase()
        {
            var options = new DbContextOptionsBuilder<TARge25ShopContext>()
                .UseInMemoryDatabase(databaseName: $"LibraryTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            Context = new TARge25ShopContext(options);
            Service = new LibraryServices(Context);
        }

        /// <summary>
        /// Seeds:
        /// - Book A: "Tarkvara testimine", Mari Tamm, 2020, IsAvailable = true
        /// - Book B: "Andmebaaside alused", Jaan Kask, 2010, IsAvailable = false
        /// - Book C: "Veebirakendused", Liis Saar, 2020, IsAvailable = true
        /// - Reader A: Kati Kask, kati.kask@example.test
        /// - Active Loan: Book B borrowed by Reader A with ReturnDate = null
        /// </summary>
        protected async Task<SeededLibraryData> SeedStandardLibraryDataAsync()
        {
            var bookA = new Book
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };

            var bookB = new Book
            {
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            var bookC = new Book
            {
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };

            var readerA = new Reader
            {
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            Context.Books.AddRange(bookA, bookB, bookC);
            Context.Readers.Add(readerA);
            await Context.SaveChangesAsync();

            var activeLoan = new Loan
            {
                BookId = bookB.Id,
                ReaderId = readerA.Id,
                LoanDate = new DateTime(2026, 11, 1, 10, 0, 0),
                ReturnDate = null,
                Book = bookB,
                Reader = readerA
            };

            Context.Loans.Add(activeLoan);
            await Context.SaveChangesAsync();

            return new SeededLibraryData(bookA, bookB, bookC, readerA, activeLoan);
        }

        public void Dispose()
        {
            Context.Dispose();
            GC.SuppressFinalize(this);
        }

        protected sealed record SeededLibraryData(
            Book BookA,
            Book BookB,
            Book BookC,
            Reader ReaderA,
            Loan ActiveLoan);
    }
}
