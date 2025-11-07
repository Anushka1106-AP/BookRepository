using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    
    [HttpPost]
    public async Task<IActionResult> AddBook([FromBody] Book book)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var exists = await _context.Books.AnyAsync(b => b.ISBN == book.ISBN);
        if (exists) return Conflict("ISBN already exists.");

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBooks), new { id = book.BookId }, book);
    }

    [HttpGet]
    public async Task<IActionResult> GetBooks()
    {
        var books = await _context.Books
            .Select(b => new
            {
                b.BookId,
                b.Title,
                b.Author,
                b.ISBN,
                b.PublishedYear,
                b.AvailableCopies,
                IsAvailable = b.AvailableCopies > 0
            })
            .ToListAsync();

        return Ok(books);
    }
}
