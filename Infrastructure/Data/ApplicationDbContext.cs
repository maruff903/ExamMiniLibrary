using Domain.Enteties;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();//{get;set;}
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Borrow> Borrows => Set<Borrow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).HasMaxLength(100).IsRequired();
            entity.Property(category => category.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).HasMaxLength(200).IsRequired();
            entity.Property(book => book.Author).HasMaxLength(150).IsRequired();
            entity.Property(book => book.Price).HasColumnType("decimal(18,2)").IsRequired();

            entity.HasOne(book => book.Category)
                .WithMany(category => category.Books)
                .HasForeignKey(book => book.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(book => book.CategoryId);
            entity.HasIndex(book => book.Title);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(member => member.Id);
            entity.Property(member => member.FullName).HasMaxLength(150).IsRequired();
            entity.Property(member => member.Email).HasMaxLength(200).IsRequired();
            entity.Property(member => member.RegisteredAt).IsRequired();
            entity.HasIndex(member => member.Email).IsUnique();
        });

        modelBuilder.Entity<Borrow>(entity =>
        {
            entity.HasKey(borrow => borrow.Id);
            entity.Property(borrow => borrow.BorrowDate).IsRequired();

            entity.HasOne(borrow => borrow.Book)
                .WithMany(book => book.Borrows)
                .HasForeignKey(borrow => borrow.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(borrow => borrow.Member)
                .WithMany(member => member.Borrows)
                .HasForeignKey(borrow => borrow.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(borrow => borrow.BookId);
            entity.HasIndex(borrow => borrow.MemberId);
            entity.HasIndex(borrow => borrow.ReturnDate);
        });
    }
}
