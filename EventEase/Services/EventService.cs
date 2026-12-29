using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    public List<EventItem> Events { get; } =
    [
        new EventItem
        {
            Id = 1,
            Name = "Community Tech Fair",
            Date = new DateTime(2026, 1, 18, 10, 0, 0),
            Location = "Central Community Hall"
        },
        new EventItem
        {
            Id = 2,
            Name = "Blazor Beginner Workshop",
            Date = new DateTime(2026, 2, 8, 14, 30, 0),
            Location = "Innovation Lab"
        },
        new EventItem
        {
            Id = 3,
            Name = "Summer Music Evening",
            Date = new DateTime(2026, 6, 20, 18, 0, 0),
            Location = "Riverside Park"
        }
    ];

    public EventItem? GetById(int id) => Events.FirstOrDefault(eventItem => eventItem.Id == id);
}
