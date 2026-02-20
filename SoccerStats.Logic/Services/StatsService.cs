using Microsoft.EntityFrameworkCore;
using SoccerStats.Database;
using SoccerStats.Logic.DTOs;

namespace SoccerStats.Logic.Services;

public class StatsService
{
    private readonly SoccerDbContext _db;
    public StatsService(SoccerDbContext db) => _db = db;

    public async Task<List<LeagueTableEntry>> GetLeagueTable()
    {
        var teams = await _db.Teams.ToListAsync();
        var matches = await _db.Matches.ToListAsync();
        var table = new List<LeagueTableEntry>();

        foreach (var team in teams)
        {
            var entry = new LeagueTableEntry { TeamId = team.Id, TeamName = team.Name };
            var homeMatches = matches.Where(m => m.HomeTeamId == team.Id);
            var awayMatches = matches.Where(m => m.AwayTeamId == team.Id);

            foreach (var m in homeMatches)
            {
                entry.Played++;
                entry.GoalsFor += m.HomeScore;
                entry.GoalsAgainst += m.AwayScore;
                if (m.HomeScore > m.AwayScore) { entry.Won++; entry.Points += 3; }
                else if (m.HomeScore == m.AwayScore) { entry.Drawn++; entry.Points += 1; }
                else entry.Lost++;
            }
            foreach (var m in awayMatches)
            {
                entry.Played++;
                entry.GoalsFor += m.AwayScore;
                entry.GoalsAgainst += m.HomeScore;
                if (m.AwayScore > m.HomeScore) { entry.Won++; entry.Points += 3; }
                else if (m.AwayScore == m.HomeScore) { entry.Drawn++; entry.Points += 1; }
                else entry.Lost++;
            }
            entry.GoalDifference = entry.GoalsFor - entry.GoalsAgainst;
            table.Add(entry);
        }

        return table.OrderByDescending(e => e.Points).ThenByDescending(e => e.GoalDifference).ThenByDescending(e => e.GoalsFor).ToList();
    }

    public async Task<List<TopScorerDto>> GetTopScorers(int count = 10) =>
        await _db.Goals.Where(g => !g.IsOwnGoal)
            .GroupBy(g => g.PlayerId)
            .Select(g => new TopScorerDto
            {
                PlayerId = g.Key,
                Goals = g.Count(),
                PlayerName = g.First().Player.FirstName + " " + g.First().Player.LastName,
                TeamName = g.First().Player.Team.Name
            })
            .OrderByDescending(x => x.Goals)
            .Take(count)
            .ToListAsync();

    public async Task<PlayerStatsDto?> GetPlayerStats(int playerId)
    {
        var player = await _db.Players.Include(p => p.Team).Include(p => p.Goals).FirstOrDefaultAsync(p => p.Id == playerId);
        if (player == null) return null;
        return new PlayerStatsDto
        {
            PlayerId = player.Id,
            PlayerName = $"{player.FirstName} {player.LastName}",
            TeamName = player.Team.Name,
            Position = player.Position.ToString(),
            TotalGoals = player.Goals.Count(g => !g.IsOwnGoal),
            Penalties = player.Goals.Count(g => g.IsPenalty),
            OwnGoals = player.Goals.Count(g => g.IsOwnGoal),
            MatchesWithGoals = player.Goals.Select(g => g.MatchId).Distinct().Count()
        };
    }
}
