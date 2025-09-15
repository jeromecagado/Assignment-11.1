using Assignment_11._1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Data
{
    public class DbInitializer
    {
        public static async Task EnsureCreatedAndSeedAsync(IDbContextFactory<AppDbContext> facotry)
        {
            using var db = await facotry.CreateDbContextAsync();

            // crete DB/Tables 
            await db.Database.EnsureCreatedAsync();

            // seed data if no books
            if (!await db.Books.AnyAsync())
            {
                db.Books.AddRange(
                    new Book { ISBN = "978-0131103627", Name = "The C Programming Language", Author = "Brian W. Kernighan, Dennis M. Ritchie", Description = "Tech Book about C."},
                    new Book { ISBN = "978-0201633610", Name = "Design Patterns: Elements of Reusable Object-Oriented Software", Author = "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides", Description = "Book about Design Patterns."},
                    new Book { ISBN = "978-0132350884", Name = "Clean Code: A Handbook of Agile Software Craftsmanship", Author = "Robert C. Martin", Description = "Book about writing clean code."}
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
