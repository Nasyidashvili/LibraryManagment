using Dapper;
using Library.Shared.Data.Interface;
using Library.Shared.Models;
using Library.Shared.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Shared.Repository.Implementation
{
    public class BookRepository : IBookRepository
    {
        private readonly IDBConnectionFactory _dbConnectionFactory;

        public BookRepository(IDBConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<bool> AddBookAsync(Book book)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            var query = "INSERT INTO Books (Isbn, Title, Author, PublishedYear) VALUES (@Isbn, @Title, @Author, @PublishedYear)";
            var result = await connection.ExecuteAsync(query, book);
            return result > 0;
        }

        public async Task<List<Book>> GetBooksAsync(string? search)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            var query = """
                SELECT Id, Isbn, Title, Author, PublishedYear, CreatedAt
                FROM Books
                WHERE @Search IS NULL
                   OR Title LIKE '%' + @Search + '%'
                   OR Author LIKE '%' + @Search + '%'
                ORDER BY Id;
                """;
            return (await connection.QueryAsync<Book>(query, new { Search = search }))
                                   .ToList();
        }

        public async Task<Book?> GetBookById(int id)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            var query = "SELECT Id, Isbn, Title, Author, PublishedYear, CreatedAt FROM Books WHERE Id = @Id";
            return await connection.QuerySingleOrDefaultAsync<Book>(query, new { Id = id });
        }

        public async Task<bool> AddCopyBookAsync(int bookId, string InventoryCode)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            var query = "INSERT INTO BooksCopies (BookId, InvetoryCode) VALUES (@BookId, @InventoryCode)";
            var result = await connection.ExecuteAsync(query, new { BookId = bookId, InventoryCode });
            return result > 0;
        }

        public async Task<bool> IsbnExistsAsync(string isbn)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            var query = "SELECT COUNT(1) FROM Books WHERE Isbn = @Isbn";
            var count = await connection.ExecuteScalarAsync<int>(query, new { Isbn = isbn });
            return count > 0;
        }

        public async Task<bool> InventoryCodeExistsAsync(string inventoryCode)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            var query = "SELECT COUNT(1) FROM BooksCopies WHERE InvetoryCode = @InventoryCode";
            var count = await connection.ExecuteScalarAsync<int>(query, new { InventoryCode = inventoryCode });
            return count > 0;
        }
    }
}
