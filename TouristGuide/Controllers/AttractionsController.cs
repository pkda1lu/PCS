using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class AttractionsController : Controller
{
    private readonly AppDbContext _db;

    public AttractionsController(AppDbContext db) => _db = db;

    /// <summary>Подробная информация о достопримечательности.</summary>
    public async Task<IActionResult> Details(int id)
    {
        var attraction = await _db.Attractions
            .Include(a => a.City)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (attraction is null)
            return NotFound();

        return View(attraction);
    }
}
