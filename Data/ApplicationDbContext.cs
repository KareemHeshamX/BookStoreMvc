using BookStoreMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreMvc.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Description = "A handbook of agile software craftsmanship.", Price = 30, Quantity = 10, Category = "Programming", ImageUrl = "/images/clean-code.png" },
            new Book { Id = 2, Title = "Atomic Habits", Author = "James Clear", Description = "Build good habits and break bad ones.", Price = 20, Quantity = 15, Category = "Self-Development", ImageUrl = "/images/atomic-habits.png" }
        );
    }
}
