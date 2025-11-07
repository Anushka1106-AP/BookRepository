using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly LibraryContext _context;

    public MembersController(LibraryContext context)
    {
        _context = context;
    }


    [HttpPost]
    public async Task<IActionResult> AddMember([FromBody] Member member)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var exists = await _context.Members.AnyAsync(m => m.Email == member.Email);
        if (exists) return Conflict("Email already exists.");

        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(AddMember), new { id = member.MemberId }, member);
    }
}
