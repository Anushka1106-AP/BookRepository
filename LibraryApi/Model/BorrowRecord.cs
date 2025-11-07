using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryApi.Models;

public class BorrowRecord
{
    [Key]
    public int BorrowId { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    [Required]
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public DateTime BorrowDate { get; set; } = DateTime.Now;

    public DateTime? ReturnDate { get; set; }

    public bool IsReturned { get; set; } = false;
}
