using LiveScore.Data;
using LiveScore.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LiveScore.Services;

public class MatchUpdaterService : BackgroundService
{
    const string ReceiveScoreUpdateController = "ReceiveScoreUpdate";

    public IServiceScopeFactory _scopeFactory;
    public IHubContext<ScoreHub> _hubContext;

    public MatchUpdaterService(IServiceScopeFactory scopeFactory, IHubContext<ScoreHub> hubContext)
    {
        _scopeFactory = scopeFactory;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var match = await db.Matches.FirstOrDefaultAsync();

            if (match != null)
            {
                match.HomeScore++;
                await db.SaveChangesAsync();

                var scopeUpdate = new
                {
                    HomeTeam = match.HomeTeam,
                    AwayTeam = match.AwayTeam,
                    HomeScore = match.HomeScore,
                    AwayScore = match.AwayScore
                };

                await _hubContext.Clients.All.SendAsync(ReceiveScoreUpdateController, scopeUpdate, stoppingToken);
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
