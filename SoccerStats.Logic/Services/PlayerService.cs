using Microsoft.EntityFrameworkCore;
using SoccerStats.Database;
using SoccerStats.Database.Entities;
using SoccerStats.Logic.DTOs;

namespace SoccerStats.Logic.Services;

public class PlayerService
{
    private readonly SoccerDbContext _db;
    public PlayerService(SoccerDbContext db) => _db = db;

    public async Task<List<Player>> GetAll() => await _db.Players.Include(p => p.Team).ToListAsync();
    public async Task<List<Player>> GetByTeam(int teamId) => await _db.Players.Include(p => p.Team).Where(p => p.TeamId == teamId).ToListAsync();
    public async Task<Player?> GetById(int id) => await _db.Players.Include(p => p.Team).Include(p => p.Goals).FirstOrDefaultAsync(p => p.Id == id);
    public async Task<Player> Create(Player player) { _db.Players.Add(player); await _db.SaveChangesAsync(); return player; }
    public async Task Update(Player player) { _db.Players.Update(player); await _db.SaveChangesAsync(); }
    public async Task Delete(int id) { var p = await _db.Players.FindAsync(id); if (p != null) { _db.Players.Remove(p); await _db.SaveChangesAsync(); } }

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
}
