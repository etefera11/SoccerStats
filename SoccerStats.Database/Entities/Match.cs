namespace SoccerStats.Database.Entities;

public class Match
{
    public int Id { get; set; }
    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;
    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;
    public DateTime MatchDate { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public string Venue { get; set; } = "";
    public string Season { get; set; } = "";
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
}
