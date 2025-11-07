using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Book
{
    [Key]
    public int BookId { get; set; }

    [Required]
    public string Title { get; set; } = null!;

    [Required]
    public string Author { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string ISBN { get; set; } = null!;

    [Required]
    [Range(1000, 9999)]
    public int PublishedYear { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int AvailableCopies { get; set; }
}
