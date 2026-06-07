using System.ComponentModel.DataAnnotations;

namespace ContactsApp.Models;

public class Contact
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(20)]
    public string? MobilePhone { get; set; }

    [StringLength(100)]
    public string? JobTitle { get; set; }

    public DateOnly? BirthDate { get; set; }
}
