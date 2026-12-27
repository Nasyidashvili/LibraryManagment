using Library.Shared.Models;
using Library.Shared.Repository.Interface;
using Library.Shared.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Shared.Services.Implementation
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<(bool Success, string Message)> AddBookAsync(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Isbn) || string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            {
                return (false, "ISBN, title and author are required");
            }

            var checkIfIsbnExists = await _bookRepository.IsbnExistsAsync(book.Isbn);
            if (checkIfIsbnExists)
            {
                return (false, "A book with the same ISBN already exists.");
            }

            var success = await _bookRepository.AddBookAsync(book);
            return success ? (true, "Book added successfully.") : (false, "Failed to add book.");
        }

        public async Task<List<Book>> GetBooksAsync(string? search)
        {
            search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
            return await _bookRepository.GetBooksAsync(search);
        }

        public async Task<Book?> GetBookById(int id)
        {
            return await _bookRepository.GetBookById(id);
        }

        public async Task<(bool Success, string Message)> AddCopyBookAsync(int bookId, string inventoryCode)
        {
            var getBookId = await _bookRepository.GetBookById(bookId);

            if (getBookId == null)
            {
                return (false, "Book not found.");
            }

            var checkIfInventoryCodeExists = await _bookRepository.InventoryCodeExistsAsync(inventoryCode);
            if (checkIfInventoryCodeExists)
            {
                return (false, "A copy with the same inventory code already exists.");
            }

            var added = await _bookRepository.AddCopyBookAsync(bookId, inventoryCode);
            return added ? (true, "Copy added successfully.") : (false, "Failed to add copy.");
        }
    }
}
