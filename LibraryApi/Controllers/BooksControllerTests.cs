using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class BooksControllerTests
{
    private readonly BooksController _controller;
    private readonly LibraryContext _context;

    public BooksControllerTests()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        _context = new LibraryContext(options);
        _controller = new BooksController(_context);
    }

   // [Fact]
    public async Task AddBook_Should_Add_Book()
    {
        var book = new Book { Title = "Test Book", Author = "Author", ISBN = "12345", PublishedYear = 2023, AvailableCopies = 5 };
        var result = await _controller.AddBook(book);

        Assert.NotNull(result);
        Assert.Equal(1, _context.Books.Count());
    }
}
