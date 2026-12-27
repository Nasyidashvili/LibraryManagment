using Library.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Shared.Repository.Interface
{
    public interface IBookRepository
    {
        Task<bool> AddBookAsync(Book book);
        Task<List<Book>> GetBooksAsync(string? search);
        Task<Book?> GetBookById(int id);
        Task<bool> AddCopyBookAsync(int bookId, string InventoryCode);
        Task<bool> IsbnExistsAsync(string isbn);
        Task<bool> InventoryCodeExistsAsync(string inventoryCode);
    }
}
