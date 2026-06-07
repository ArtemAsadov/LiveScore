using LiveScore.Models;

public class Match
{
    public int Id { get; set; }

    // Связь с таблицей Team
    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;

    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;

    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public bool IsLive { get; set; }
}