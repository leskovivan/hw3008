using Microsoft.EntityFrameworkCore;
using WebApplication11.Models;

namespace WebApplication11.Data
{
    public class DbInit
    {
        public static async Task InitializeContentAsync(ApplicationContext context)
        {
            if (await context.Books.AnyAsync())
                return;

            context.Books.AddRange(
                new Book { Title = "The Great Gatsby", Genre = "Novel", Author = "F. Scott Fitzgerald", Price = 10.99m },
                new Book { Title = "1984", Genre = "Dystopian", Author = "George Orwell", Price = 9.99m },
                new Book { Title = "To Kill a Mockingbird", Genre = "Novel", Author = "Harper Lee", Price = 12.99m },
                new Book { Title = "Moby-Dick", Genre = "Adventure", Author = "Herman Melville", Price = 11.99m },
                new Book { Title = "Pride and Prejudice", Genre = "Romance", Author = "Jane Austen", Price = 8.99m },
                new Book { Title = "War and Peace", Genre = "Historical", Author = "Leo Tolstoy", Price = 14.99m }
            );

            await context.SaveChangesAsync();
        }
    }
}
