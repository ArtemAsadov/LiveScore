using LiveScore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LiveScore.Controllers;

public class MatchController : Controller
{
    private readonly AppDbContext _db;

    public MatchController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Match/Details?id=1 (или через динамический маршрут /final-2024)
    public async Task<IActionResult> Details(int id)
    {
        var match = await _db.Matches.FirstOrDefaultAsync(m => m.Id == id);
        if (match == null) return NotFound();

        return View(match);
    }
}