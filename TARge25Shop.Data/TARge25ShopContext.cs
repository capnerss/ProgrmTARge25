using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;


namespace TARge25Shop.Data
{

    /// Primary Entity Framework Core database context for the application.

    public class TARge25ShopContext : IdentityDbContext<ApplicationUser>
    {
        public TARge25ShopContext(DbContextOptions<TARge25ShopContext> options)
            : base(options) { }


        public DbSet<Spaceship> Spaceships { get; set; }
        public DbSet<Kindergarten> Kindergartens { get; set; }
        public DbSet<FileToApi> FileToApis { get; set; }
        public DbSet<RealEstate> RealEstates { get; set; }
        public DbSet<FileToDatabase> FileToDatabases { get; set; }

        // Library information system tables (Books, Readers, and Loans)
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Keep ASP.NET Core Identity schema mappings intact
            base.OnModelCreating(builder);

            // Configure Book entity properties
            builder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired().HasMaxLength(250);
                entity.Property(b => b.Author).IsRequired().HasMaxLength(200);
            });

            // Configure Reader entity properties
            builder.Entity<Reader>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.FullName).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Email).IsRequired().HasMaxLength(250);
            });

            // Configure Loan relationships:
            // - One Book can have many Loans (1:N) via BookId
            // - One Reader can have many Loans (1:N) via ReaderId
            // DeleteBehavior.Restrict prevents accidental cascade deletion of loan history when a Book or Reader is referenced.
            builder.Entity<Loan>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.HasOne(l => l.Book)
                    .WithMany(b => b.Loans)
                    .HasForeignKey(l => l.BookId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.Reader)
                    .WithMany(r => r.Loans)
                    .HasForeignKey(l => l.ReaderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
