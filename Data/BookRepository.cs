using Assignment_11._1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Data
{
    public class BookRepository : IBookRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public BookRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        // Read: All books
        public async Task<List<Book>> GetAllAsync()
        {
            using var db = await _factory.CreateDbContextAsync();
            return await db.Books
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .ToListAsync();
        }

        // Read: One book by ISBN(primary key)
        public async Task<Book?> GetByIsbnAsync(string isbn)
        {
            using var db = await _factory.CreateDbContextAsync();
            return await db.Books.FindAsync(isbn);
        }

        // Check: If a book with given ISBN exists
        public async Task<bool> ExistsAsync(string isbn)
        {
            using var db = await _factory.CreateDbContextAsync();
            return await db.Books.AnyAsync(b => b.ISBN == isbn);
        }

        // Create: Add a new book if ISBN does not exist
        public async Task AddAsync(Book book)
        {
            using var db = await _factory.CreateDbContextAsync();

            // check if book exists
            if (await db.Books.AnyAsync(b => b.ISBN == book.ISBN))
            {
                throw new InvalidOperationException($"A book with ISBN '{book.ISBN}' already exists.");
            }

            db.Books.Add(book);
            await db.SaveChangesAsync();
        }

        // Update: edit an existing book
        public async Task UpdateAsync(Book book)
        {
            using var db = await _factory.CreateDbContextAsync();

            var existing = await db.Books.FindAsync(book.ISBN);
            if (existing is null)
            {
                throw new KeyNotFoundException($"No book found with ISBN '{book.ISBN}'.");
            }

            existing.Name = book.Name;
            existing.Author = book.Author;
            existing.Description = book.Description;

            await db.SaveChangesAsync();
        }

        // Delete: remove by ISBN
        public async Task DeleteAsync(string isbn)
        {
            using var db = await _factory.CreateDbContextAsync();
            var entity = await db.Books.FindAsync(isbn);
            if (entity is null) return;

            db.Books.Remove(entity);
            await db.SaveChangesAsync();
        }
    }
}
