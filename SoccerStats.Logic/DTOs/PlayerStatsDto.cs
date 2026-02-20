namespace SoccerStats.Logic.DTOs;

public class PlayerStatsDto
{
    public int PlayerId { get; set; }
    public string PlayerName { get; set; } = "";
    public string TeamName { get; set; } = "";
    public string Position { get; set; } = "";
    public int TotalGoals { get; set; }
    public int Penalties { get; set; }
    public int OwnGoals { get; set; }
    public int MatchesWithGoals { get; set; }
}
