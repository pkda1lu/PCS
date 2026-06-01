using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class CitiesController : Controller
{
    private readonly AppDbContext _db;

    public CitiesController(AppDbContext db) => _db = db;

    /// <summary>Главная страница: список городов с поиском по названию.</summary>
    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Models.City> query = _db.Cities;

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search));

        ViewBag.Search = search;
        var cities = await query.OrderBy(c => c.Name).ToListAsync();
        return View(cities);
    }

    /// <summary>Подробная информация о городе и его достопримечательностях.</summary>
    public async Task<IActionResult> Details(int id)
    {
        var city = await _db.Cities
            .Include(c => c.Attractions)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (city is null)
            return NotFound();

        return View(city);
    }

    public IActionResult Error() => View();
}
