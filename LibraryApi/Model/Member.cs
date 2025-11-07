using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Member
{
    [Key]
    public int MemberId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public DateTime JoinDate { get; set; } = DateTime.Now;
}
