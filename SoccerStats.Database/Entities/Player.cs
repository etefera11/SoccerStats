namespace SoccerStats.Database.Entities;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public Position Position { get; set; }
    public int JerseyNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
}
