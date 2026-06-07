using LiveScore.Models;
using Microsoft.EntityFrameworkCore;

namespace LiveScore.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Match> Matches { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<DynamicRoute> DynamicRoutes { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Используем локальный файл БД. Он создастся сам в папке проекта.
        optionsBuilder.UseSqlite("Data Source=live_score.db");
    }
}