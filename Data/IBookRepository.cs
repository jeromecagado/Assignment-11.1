using Assignment_11._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Data
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();     // return all books
        Task<Book?> GetByIsbnAsync(string isbn);  // fetches a book by its ISBN
        Task<bool> ExistsAsync(string isbn); // check if a book with given ISBN exists
        Task AddAsync(Book book); // add a new book if ISBN does not exist
        Task UpdateAsync(Book book); // update a book if ISBN exists
        Task DeleteAsync(string isbn); // delete a book if ISBN exists
    }
}
