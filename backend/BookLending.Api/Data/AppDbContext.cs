using BookLending.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLending.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // One active loan per copy: unique BookCopyId only where ReturnedAt is null.
        modelBuilder.Entity<Loan>()
            .HasIndex(loan => loan.BookCopyId)
            .IsUnique()
            .HasFilter("ReturnedAt IS NULL")
            .HasDatabaseName("UX_Loans_Active_BookCopyId");
    }
}
