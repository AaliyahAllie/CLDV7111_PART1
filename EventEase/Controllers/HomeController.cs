using EventEase.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly EventEaseContext _context;

    public HomeController(EventEaseContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            Venues = _context.Venues.ToList(),
            Events = _context.Events.ToList(),
            Bookings = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .ToList()
        };

        return View(model);
    }
}