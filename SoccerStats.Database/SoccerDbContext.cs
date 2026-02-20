using Microsoft.EntityFrameworkCore;
using SoccerStats.Database.Entities;

namespace SoccerStats.Database;

public class SoccerDbContext : DbContext
{
    public SoccerDbContext(DbContextOptions<SoccerDbContext> options) : base(options) { }

    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Goal> Goals => Set<Goal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Match>(e =>
        {
            e.HasOne(m => m.HomeTeam).WithMany(t => t.HomeMatches).HasForeignKey(m => m.HomeTeamId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.AwayTeam).WithMany(t => t.AwayMatches).HasForeignKey(m => m.AwayTeamId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Goal>(e =>
        {
            e.HasOne(g => g.Match).WithMany(m => m.Goals).HasForeignKey(g => g.MatchId);
            e.HasOne(g => g.Player).WithMany(p => p.Goals).HasForeignKey(g => g.PlayerId);
        });

        modelBuilder.Entity<Player>(e =>
        {
            e.HasOne(p => p.Team).WithMany(t => t.Players).HasForeignKey(p => p.TeamId);
        });
    }
}
