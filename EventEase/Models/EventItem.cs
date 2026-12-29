namespace EventEase.Models;

using System.ComponentModel.DataAnnotations;

public class EventItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Location must be between 3 and 150 characters.")]
    public string Location { get; set; } = string.Empty;
}
