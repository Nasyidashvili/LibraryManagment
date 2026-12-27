using Library.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Shared.Services.Interface
{
    public interface IBookService
    {
        Task<(bool Success, string Message)> AddBookAsync(Book book);
        Task<List<Book>> GetBooksAsync(string? search);
        Task<Book?> GetBookById(int id);
        Task<(bool Success, string Message)> AddCopyBookAsync(int bookId, string InventoryCode);
    }
}
