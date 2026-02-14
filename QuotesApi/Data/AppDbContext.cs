using Microsoft.EntityFrameworkCore;
using QuotesApi.Models;

namespace QuotesApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Quote> Quotes { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed data for testing
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "inspiration" },
                new Category { Id = 2, Name = "humor" },
                new Category { Id = 3, Name = "technology" }
            );

            modelBuilder.Entity<Quote>().HasData(
                new Quote { Id = 1, Text = "The only way to do great work is to love what you do.", Author = "Steve Jobs", CategoryId = 1 },
                new Quote { Id = 2, Text = "I have not failed. I've just found 10,000 ways that won't work.", Author = "Thomas Edison", CategoryId = 3 },
                new Quote { Id = 3, Text = "Code is like humor. When you have to explain it, it's bad.", Author = "Cory House", CategoryId = 2 }
            );
        }
    }
}
