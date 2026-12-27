using Library.Shared.Models;
using Library.Shared.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Library.Librarian.Controllers
{
    [Route("api/[Controller]/[action]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(Book book)
        {
            var (success, message) = await _bookService.AddBookAsync(book);

            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks(string? search)
        {
            var books = await _bookService.GetBooksAsync(search);
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _bookService.GetBookById(id);
            return book != null ? Ok(book) : NotFound(new { message = "Book not found." });
        }

        [HttpPost]
        public async Task<IActionResult> AddCopyBook(int bookId, string inventoryCode)
        {
            var (success, message) = await _bookService.AddCopyBookAsync(bookId, inventoryCode);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }
    }
}
