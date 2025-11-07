using LibraryApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly LibraryContext _context;

    public ReportsController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet("top-borrowed")]
    public async Task<IActionResult> TopBorrowed()
    {
        var topBooks = await _context.BorrowRecords
            .GroupBy(br => br.Book)
            .Select(g => new
            {
                g.Key.BookId,
                g.Key.Title,
                BorrowCount = g.Count()
            })
            .OrderByDescending(x => x.BorrowCount)
            .Take(5)
            .ToListAsync();

        return Ok(topBooks);
    }


    [HttpGet("overdue")]
    public async Task<IActionResult> OverdueBooks()
    {
        var overdue = await _context.BorrowRecords
            .Include(br => br.Book)
            .Include(br => br.Member)
            .Where(br => !br.IsReturned && br.BorrowDate.AddDays(14) < DateTime.Now)
            .Select(br => new
            {
                br.BorrowId,
                br.Book.Title,
                br.Member.Name,
                br.BorrowDate
            })
            .ToListAsync();

        return Ok(overdue);
    }
}
