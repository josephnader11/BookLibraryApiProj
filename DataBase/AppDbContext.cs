using Microsoft.EntityFrameworkCore;
using BookLibraryApiProj.Models;
using BookLibraryApiProj.DataBase;

namespace BookLibraryApiProj.DataBase
{
    public class AppDbContext : DbContext   // ✅ must inherit from DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets = tables in the database
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookBorrowing> BookBorrowings { get; set; }
        public DbSet<BookCategory> BookCategories { get; set; }



        // Optional: configure relationships explicitly
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId);

            modelBuilder.Entity<BookBorrowing>()
                .HasOne(bb => bb.Book)
                .WithMany()
                .HasForeignKey(bb => bb.BookId);
        }
    }
}