using EventEase.Models;

public class HomeViewModel
{
    public List<Venue> Venues { get; set; } = new List<Venue>();
    public List<Event> Events { get; set; } = new List<Event>();
    public List<Booking> Bookings { get; set; } = new List<Booking>();
}