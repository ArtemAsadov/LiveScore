using LiveScore.Data;
using LiveScore.Hubs;
using LiveScore.Middleware;
using LiveScore.Models;
using LiveScore.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddSignalR();
builder.Services.AddMemoryCache();
builder.Services.AddHostedService<MatchUpdaterService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Сидинг
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // 1. Сначала создаем команды
    if (!db.Teams.Any())
    {
        var spartak = new Team
        {
            Name = "Спартак",
            Slug = "spartak",
            City = "Москва",
            Stadium = "Открытие Арена",
            Description = "Народная команда"
        };
        var zenit = new Team
        {
            Name = "Зенит",
            Slug = "zenit",
            City = "Санкт-Петербург",
            Stadium = "Газпром Арена",
            Description = "Действующий чемпион"
        };

        db.Teams.AddRange(spartak, zenit);
        await db.SaveChangesAsync(); // Сохраняем, чтобы получились Id

        // 2. Создаем матч, привязывая его к ID команд
        db.Matches.Add(new Match
        {
            HomeTeamId = spartak.Id,
            AwayTeamId = zenit.Id,
            HomeScore = 0,
            AwayScore = 0,
            IsLive = true
        });
        await db.SaveChangesAsync();
    }
        // Сидинг динамических маршрутов
        if (!db.DynamicRoutes.Any())
    {
        db.DynamicRoutes.AddRange(
            new DynamicRoute
            {
                SourceUrl = "/final-2024",
                TargetController = "Match",
                TargetAction = "Details",
                Parameters = "{\"id\": 1}"
            },
            new DynamicRoute
            {
                SourceUrl = "/super-match",
                TargetController = "Match",
                TargetAction = "Details",
                Parameters = "{\"id\": 1}"
            }
        );
        await db.SaveChangesAsync();
    }
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// ВАЖНО: Динамическая маршрутизация должна быть ДО UseRouting!
app.UseMiddleware<DynamicRoutingMiddleware>();

app.UseRouting();
app.UseAuthorization();

app.MapHub<ScoreHub>("/score");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();