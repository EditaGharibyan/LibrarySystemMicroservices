using Microsoft.EntityFrameworkCore;
using LibraryService.Models;

namespace LibraryService.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = Guid.NewGuid(), Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0-7432-7356-5", IsAvailable = true, CreatedAt = new DateTime(2025, 10, 31) },
                new Book { Id = Guid.NewGuid(), Title = "1984", Author = "George Orwell", ISBN = "978-0-452-28423-4", IsAvailable = true, CreatedAt = new DateTime(2025, 10, 31) },
                new Book { Id = Guid.NewGuid(), Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "978-0-06-112008-4", IsAvailable = true, CreatedAt = new DateTime(2025, 10, 31) }
            );
        }
    }
}