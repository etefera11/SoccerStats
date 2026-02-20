using Microsoft.EntityFrameworkCore;
using SoccerStats.Database;
using SoccerStats.Database.Entities;

namespace SoccerStats.Logic.Services;

public class MatchService
{
    private readonly SoccerDbContext _db;
    public MatchService(SoccerDbContext db) => _db = db;

    public async Task<List<Match>> GetAll() => await _db.Matches.Include(m => m.HomeTeam).Include(m => m.AwayTeam).OrderByDescending(m => m.MatchDate).ToListAsync();
    public async Task<List<Match>> GetByTeam(int teamId) => await _db.Matches.Include(m => m.HomeTeam).Include(m => m.AwayTeam).Where(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId).OrderByDescending(m => m.MatchDate).ToListAsync();
    public async Task<Match?> GetById(int id) => await _db.Matches.Include(m => m.HomeTeam).Include(m => m.AwayTeam).Include(m => m.Goals).ThenInclude(g => g.Player).FirstOrDefaultAsync(m => m.Id == id);
    public async Task<Match> Create(Match match) { _db.Matches.Add(match); await _db.SaveChangesAsync(); return match; }
    public async Task Update(Match match) { _db.Matches.Update(match); await _db.SaveChangesAsync(); }
    public async Task Delete(int id) { var m = await _db.Matches.FindAsync(id); if (m != null) { _db.Matches.Remove(m); await _db.SaveChangesAsync(); } }
    public async Task<List<Match>> GetRecentResults(int count = 5) => await _db.Matches.Include(m => m.HomeTeam).Include(m => m.AwayTeam).OrderByDescending(m => m.MatchDate).Take(count).ToListAsync();
}
