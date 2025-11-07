using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowController : ControllerBase
{
    private readonly LibraryContext _context;

    public BorrowController(LibraryContext context)
    {
        _context = context;
    }

    [HttpPost("borrow")]
    public async Task<IActionResult> BorrowBook(int memberId, int bookId)
    {
        var member = await _context.Members.FindAsync(memberId);
        if (member == null) return NotFound("Member not found.");

        var book = await _context.Books.FindAsync(bookId);
        if (book == null) return NotFound("Book not found.");

        if (book.AvailableCopies <= 0) return BadRequest("No available copies.");

        var borrowRecord = new BorrowRecord
        {
            MemberId = memberId,
            BookId = bookId
        };

        book.AvailableCopies--;
        _context.BorrowRecords.Add(borrowRecord);
        await _context.SaveChangesAsync();

        return Ok(borrowRecord);
    }

    [HttpPost("return")]
    public async Task<IActionResult> ReturnBook(int borrowId)
    {
        var borrowRecord = await _context.BorrowRecords
            .Include(br => br.Book)
            .FirstOrDefaultAsync(br => br.BorrowId == borrowId);

        if (borrowRecord == null) return NotFound("Borrow record not found.");
        if (borrowRecord.IsReturned) return BadRequest("Book already returned.");

        borrowRecord.IsReturned = true;
        borrowRecord.ReturnDate = DateTime.Now;
        borrowRecord.Book.AvailableCopies++;

        await _context.SaveChangesAsync();
        return Ok(borrowRecord);
    }
}
