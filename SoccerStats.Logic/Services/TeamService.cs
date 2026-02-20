using Microsoft.EntityFrameworkCore;
using SoccerStats.Database;
using SoccerStats.Database.Entities;

namespace SoccerStats.Logic.Services;

public class TeamService
{
    private readonly SoccerDbContext _db;
    public TeamService(SoccerDbContext db) => _db = db;

    public async Task<List<Team>> GetAll() => await _db.Teams.ToListAsync();
    public async Task<Team?> GetById(int id) => await _db.Teams.Include(t => t.Players).FirstOrDefaultAsync(t => t.Id == id);
    public async Task<Team> Create(Team team) { _db.Teams.Add(team); await _db.SaveChangesAsync(); return team; }
    public async Task Update(Team team) { _db.Teams.Update(team); await _db.SaveChangesAsync(); }
    public async Task Delete(int id) { var t = await _db.Teams.FindAsync(id); if (t != null) { _db.Teams.Remove(t); await _db.SaveChangesAsync(); } }
}
