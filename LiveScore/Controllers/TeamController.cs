using LiveScore.Data;
using LiveScore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LiveScore.Controllers;

public class TeamController : Controller
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;

    public TeamController(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    // GET: /team/spartak (просмотр страницы с кэшем)
    [Route("team/{slug}")]
    public async Task<IActionResult> Index(string slug)
    {
        string cacheKey = $"team_{slug}";
        bool fromCache = true;

        if (!_cache.TryGetValue(cacheKey, out Team? team))
        {
            team = await _db.Teams.FirstOrDefaultAsync(t => t.Slug == slug);
            if (team == null) return NotFound();

            _cache.Set(cacheKey, team, new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5)));

            fromCache = false;
        }

        ViewBag.FromCache = fromCache;
        return View(team);
    }

    // GET: /teams (список всех команд)
    [Route("teams")]
    public async Task<IActionResult> List()
    {
        var teams = await _db.Teams.ToListAsync();
        return View(teams);
    }

    // POST: /team/edit (сохранение изменений + инвалидация кэша)
    [HttpPost]
    [Route("team/edit")]
    public async Task<IActionResult> Edit(Team model)
    {
        Console.WriteLine($"[POST Edit] Получен запрос. Id={model.Id}, Name={model.Name}, Slug={model.Slug}");

        if (!ModelState.IsValid)
        {
            Console.WriteLine($"[POST Edit] ModelState невалиден!");
            return View("Edit", model); // Возвращаем на форму редактирования
        }

        var team = await _db.Teams.FirstOrDefaultAsync(t => t.Id == model.Id);
        if (team == null)
        {
            Console.WriteLine($"[POST Edit] Команда с Id={model.Id} не найдена!");
            return NotFound();
        }

        // Запоминаем старый slug
        string oldSlug = team.Slug;
        Console.WriteLine($"[POST Edit] Старый slug: {oldSlug}");

        // Обновляем поля
        team.Name = model.Name;
        team.Slug = model.Slug;
        team.City = model.City;
        team.Stadium = model.Stadium;
        team.Description = model.Description;

        await _db.SaveChangesAsync();
        Console.WriteLine($"[POST Edit] Данные сохранены. Новый slug: {team.Slug}");

        // Инвалидация кэша
        _cache.Remove($"team_{oldSlug}");
        _cache.Remove($"team_{team.Slug}");
        Console.WriteLine($"[POST Edit] Кэш очищен");

        // Передаём сообщение во View
        ViewBag.SuccessMessage = $"✅ Данные сохранены! Новый URL: /team/{team.Slug}";

        // Возвращаем на страницу просмотра (не на форму!)
        return View("Index", team);
    }
}