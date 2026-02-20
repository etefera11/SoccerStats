namespace SoccerStats.Logic.DTOs;

public class TopScorerDto
{
    public int PlayerId { get; set; }
    public string PlayerName { get; set; } = "";
    public string TeamName { get; set; } = "";
    public int Goals { get; set; }
}
