using LiveScore.Data;
using LiveScore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LiveScore.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    // Внедряем DbContext (он Scoped, всё ок)
    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index() // или Details(int id)
    {
        // Include подгружает связанные таблицы Team одним запросом (JOIN)
        var match = await _db.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .FirstOrDefaultAsync(m => m.IsLive);

        if (match == null) return NotFound();

        ViewBag.MatchId = match.Id;
        return View(match);
    }
}