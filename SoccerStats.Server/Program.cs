using Microsoft.EntityFrameworkCore;
using SoccerStats.Database;
using SoccerStats.Database.Entities;
using SoccerStats.Logic;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddDbContext<SoccerDbContext>(o => 
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddLogicServices();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SoccerDbContext>();
    db.Database.EnsureCreated();

    if (!db.Teams.Any())
    {
        var teams = new List<Team>
        {
            new() { Name = "Arsenal", City = "London", Stadium = "Emirates Stadium", FoundedYear = 1886 },
            new() { Name = "Chelsea", City = "London", Stadium = "Stamford Bridge", FoundedYear = 1905 },
            new() { Name = "Liverpool", City = "Liverpool", Stadium = "Anfield", FoundedYear = 1892 },
            new() { Name = "Manchester City", City = "Manchester", Stadium = "Etihad Stadium", FoundedYear = 1880 },
            new() { Name = "Manchester United", City = "Manchester", Stadium = "Old Trafford", FoundedYear = 1878 },
            new() { Name = "Tottenham", City = "London", Stadium = "Tottenham Hotspur Stadium", FoundedYear = 1882 },
        };
        db.Teams.AddRange(teams);
        db.SaveChanges();

        var players = new List<Player>
        {
            new() { FirstName = "Bukayo", LastName = "Saka", Position = Position.Forward, JerseyNumber = 7, DateOfBirth = new DateTime(2001,9,5), TeamId = 1 },
            new() { FirstName = "Martin", LastName = "Odegaard", Position = Position.Midfielder, JerseyNumber = 8, DateOfBirth = new DateTime(1998,12,17), TeamId = 1 },
            new() { FirstName = "David", LastName = "Raya", Position = Position.Goalkeeper, JerseyNumber = 22, DateOfBirth = new DateTime(1995,9,15), TeamId = 1 },
            new() { FirstName = "William", LastName = "Saliba", Position = Position.Defender, JerseyNumber = 2, DateOfBirth = new DateTime(2001,3,24), TeamId = 1 },
            new() { FirstName = "Cole", LastName = "Palmer", Position = Position.Forward, JerseyNumber = 20, DateOfBirth = new DateTime(2002,5,6), TeamId = 2 },
            new() { FirstName = "Enzo", LastName = "Fernandez", Position = Position.Midfielder, JerseyNumber = 8, DateOfBirth = new DateTime(2001,1,17), TeamId = 2 },
            new() { FirstName = "Robert", LastName = "Sanchez", Position = Position.Goalkeeper, JerseyNumber = 1, DateOfBirth = new DateTime(1997,11,18), TeamId = 2 },
            new() { FirstName = "Mohamed", LastName = "Salah", Position = Position.Forward, JerseyNumber = 11, DateOfBirth = new DateTime(1992,6,15), TeamId = 3 },
            new() { FirstName = "Virgil", LastName = "van Dijk", Position = Position.Defender, JerseyNumber = 4, DateOfBirth = new DateTime(1991,7,8), TeamId = 3 },
            new() { FirstName = "Alisson", LastName = "Becker", Position = Position.Goalkeeper, JerseyNumber = 1, DateOfBirth = new DateTime(1992,10,2), TeamId = 3 },
            new() { FirstName = "Alexis", LastName = "Mac Allister", Position = Position.Midfielder, JerseyNumber = 10, DateOfBirth = new DateTime(1998,12,24), TeamId = 3 },
            new() { FirstName = "Erling", LastName = "Haaland", Position = Position.Forward, JerseyNumber = 9, DateOfBirth = new DateTime(2000,7,21), TeamId = 4 },
            new() { FirstName = "Kevin", LastName = "De Bruyne", Position = Position.Midfielder, JerseyNumber = 17, DateOfBirth = new DateTime(1991,6,28), TeamId = 4 },
            new() { FirstName = "Ederson", LastName = "Moraes", Position = Position.Goalkeeper, JerseyNumber = 31, DateOfBirth = new DateTime(1993,8,17), TeamId = 4 },
            new() { FirstName = "Bruno", LastName = "Fernandes", Position = Position.Midfielder, JerseyNumber = 8, DateOfBirth = new DateTime(1994,9,8), TeamId = 5 },
            new() { FirstName = "Marcus", LastName = "Rashford", Position = Position.Forward, JerseyNumber = 10, DateOfBirth = new DateTime(1997,10,31), TeamId = 5 },
            new() { FirstName = "Andre", LastName = "Onana", Position = Position.Goalkeeper, JerseyNumber = 24, DateOfBirth = new DateTime(1996,4,2), TeamId = 5 },
            new() { FirstName = "Lisandro", LastName = "Martinez", Position = Position.Defender, JerseyNumber = 6, DateOfBirth = new DateTime(1998,1,18), TeamId = 5 },
            new() { FirstName = "Son", LastName = "Heung-min", Position = Position.Forward, JerseyNumber = 7, DateOfBirth = new DateTime(1992,7,8), TeamId = 6 },
            new() { FirstName = "James", LastName = "Maddison", Position = Position.Midfielder, JerseyNumber = 10, DateOfBirth = new DateTime(1996,11,23), TeamId = 6 },
            new() { FirstName = "Guglielmo", LastName = "Vicario", Position = Position.Goalkeeper, JerseyNumber = 13, DateOfBirth = new DateTime(1996,10,7), TeamId = 6 },
        };
        db.Players.AddRange(players);
        db.SaveChanges();

        var matches = new List<Match>
        {
            new() { HomeTeamId = 1, AwayTeamId = 2, MatchDate = new DateTime(2025,8,23), HomeScore = 2, AwayScore = 1, Venue = "Emirates Stadium", Season = "2025-26" },
            new() { HomeTeamId = 3, AwayTeamId = 4, MatchDate = new DateTime(2025,8,24), HomeScore = 1, AwayScore = 1, Venue = "Anfield", Season = "2025-26" },
            new() { HomeTeamId = 5, AwayTeamId = 6, MatchDate = new DateTime(2025,8,24), HomeScore = 0, AwayScore = 2, Venue = "Old Trafford", Season = "2025-26" },
            new() { HomeTeamId = 4, AwayTeamId = 1, MatchDate = new DateTime(2025,9,14), HomeScore = 3, AwayScore = 2, Venue = "Etihad Stadium", Season = "2025-26" },
            new() { HomeTeamId = 2, AwayTeamId = 3, MatchDate = new DateTime(2025,9,14), HomeScore = 0, AwayScore = 2, Venue = "Stamford Bridge", Season = "2025-26" },
            new() { HomeTeamId = 6, AwayTeamId = 4, MatchDate = new DateTime(2025,9,28), HomeScore = 1, AwayScore = 3, Venue = "Tottenham Hotspur Stadium", Season = "2025-26" },
            new() { HomeTeamId = 1, AwayTeamId = 3, MatchDate = new DateTime(2025,10,5), HomeScore = 2, AwayScore = 2, Venue = "Emirates Stadium", Season = "2025-26" },
            new() { HomeTeamId = 5, AwayTeamId = 2, MatchDate = new DateTime(2025,10,5), HomeScore = 1, AwayScore = 1, Venue = "Old Trafford", Season = "2025-26" },
            new() { HomeTeamId = 3, AwayTeamId = 6, MatchDate = new DateTime(2025,10,19), HomeScore = 3, AwayScore = 0, Venue = "Anfield", Season = "2025-26" },
            new() { HomeTeamId = 4, AwayTeamId = 5, MatchDate = new DateTime(2025,10,19), HomeScore = 2, AwayScore = 0, Venue = "Etihad Stadium", Season = "2025-26" },
            new() { HomeTeamId = 2, AwayTeamId = 6, MatchDate = new DateTime(2025,11,2), HomeScore = 3, AwayScore = 1, Venue = "Stamford Bridge", Season = "2025-26" },
            new() { HomeTeamId = 1, AwayTeamId = 5, MatchDate = new DateTime(2025,11,9), HomeScore = 3, AwayScore = 1, Venue = "Emirates Stadium", Season = "2025-26" },
            new() { HomeTeamId = 6, AwayTeamId = 2, MatchDate = new DateTime(2025,11,23), HomeScore = 2, AwayScore = 2, Venue = "Tottenham Hotspur Stadium", Season = "2025-26" },
            new() { HomeTeamId = 3, AwayTeamId = 5, MatchDate = new DateTime(2025,11,30), HomeScore = 4, AwayScore = 0, Venue = "Anfield", Season = "2025-26" },
            new() { HomeTeamId = 4, AwayTeamId = 2, MatchDate = new DateTime(2025,12,7), HomeScore = 2, AwayScore = 1, Venue = "Etihad Stadium", Season = "2025-26" },
            new() { HomeTeamId = 1, AwayTeamId = 6, MatchDate = new DateTime(2025,12,14), HomeScore = 1, AwayScore = 0, Venue = "Emirates Stadium", Season = "2025-26" },
        };
        db.Matches.AddRange(matches);
        db.SaveChanges();

        var goals = new List<Goal>
        {
            // Match 1: Arsenal 2-1 Chelsea
            new() { MatchId = 1, PlayerId = 1, Minute = 23 }, // Saka
            new() { MatchId = 1, PlayerId = 2, Minute = 67 }, // Odegaard
            new() { MatchId = 1, PlayerId = 5, Minute = 45 }, // Palmer
            // Match 2: Liverpool 1-1 Man City
            new() { MatchId = 2, PlayerId = 8, Minute = 34 }, // Salah
            new() { MatchId = 2, PlayerId = 12, Minute = 78 }, // Haaland
            // Match 3: Man Utd 0-2 Tottenham
            new() { MatchId = 3, PlayerId = 19, Minute = 12 }, // Son
            new() { MatchId = 3, PlayerId = 19, Minute = 55 }, // Son
            // Match 4: Man City 3-2 Arsenal
            new() { MatchId = 4, PlayerId = 12, Minute = 15 }, // Haaland
            new() { MatchId = 4, PlayerId = 12, Minute = 52 }, // Haaland
            new() { MatchId = 4, PlayerId = 13, Minute = 71 }, // De Bruyne
            new() { MatchId = 4, PlayerId = 1, Minute = 38 }, // Saka
            new() { MatchId = 4, PlayerId = 2, Minute = 85 }, // Odegaard
            // Match 5: Chelsea 0-2 Liverpool
            new() { MatchId = 5, PlayerId = 8, Minute = 29 }, // Salah
            new() { MatchId = 5, PlayerId = 8, Minute = 63, IsPenalty = true }, // Salah pen
            // Match 6: Tottenham 1-3 Man City
            new() { MatchId = 6, PlayerId = 19, Minute = 22 }, // Son
            new() { MatchId = 6, PlayerId = 12, Minute = 41 }, // Haaland
            new() { MatchId = 6, PlayerId = 12, Minute = 68 }, // Haaland
            new() { MatchId = 6, PlayerId = 13, Minute = 88 }, // De Bruyne
            // Match 7: Arsenal 2-2 Liverpool
            new() { MatchId = 7, PlayerId = 1, Minute = 11 }, // Saka
            new() { MatchId = 7, PlayerId = 2, Minute = 56 }, // Odegaard
            new() { MatchId = 7, PlayerId = 8, Minute = 33 }, // Salah
            new() { MatchId = 7, PlayerId = 11, Minute = 79 }, // Mac Allister
            // Match 8: Man Utd 1-1 Chelsea
            new() { MatchId = 8, PlayerId = 15, Minute = 44 }, // Bruno
            new() { MatchId = 8, PlayerId = 5, Minute = 72 }, // Palmer
            // Match 9: Liverpool 3-0 Tottenham
            new() { MatchId = 9, PlayerId = 8, Minute = 18 }, // Salah
            new() { MatchId = 9, PlayerId = 8, Minute = 54, IsPenalty = true }, // Salah pen
            new() { MatchId = 9, PlayerId = 11, Minute = 81 }, // Mac Allister
            // Match 10: Man City 2-0 Man Utd
            new() { MatchId = 10, PlayerId = 12, Minute = 37 }, // Haaland
            new() { MatchId = 10, PlayerId = 12, Minute = 90 }, // Haaland
            // Match 11: Chelsea 3-1 Tottenham
            new() { MatchId = 11, PlayerId = 5, Minute = 8 }, // Palmer
            new() { MatchId = 11, PlayerId = 5, Minute = 51 }, // Palmer
            new() { MatchId = 11, PlayerId = 6, Minute = 74 }, // Enzo
            new() { MatchId = 11, PlayerId = 20, Minute = 62 }, // Maddison
            // Match 12: Arsenal 3-1 Man Utd
            new() { MatchId = 12, PlayerId = 1, Minute = 14 }, // Saka
            new() { MatchId = 12, PlayerId = 1, Minute = 59 }, // Saka
            new() { MatchId = 12, PlayerId = 2, Minute = 77 }, // Odegaard
            new() { MatchId = 12, PlayerId = 16, Minute = 43 }, // Rashford
            // Match 13: Tottenham 2-2 Chelsea
            new() { MatchId = 13, PlayerId = 19, Minute = 31 }, // Son
            new() { MatchId = 13, PlayerId = 20, Minute = 66 }, // Maddison
            new() { MatchId = 13, PlayerId = 5, Minute = 48 }, // Palmer
            new() { MatchId = 13, PlayerId = 6, Minute = 89 }, // Enzo
            // Match 14: Liverpool 4-0 Man Utd
            new() { MatchId = 14, PlayerId = 8, Minute = 7 }, // Salah
            new() { MatchId = 14, PlayerId = 8, Minute = 42 }, // Salah
            new() { MatchId = 14, PlayerId = 11, Minute = 61 }, // Mac Allister
            new() { MatchId = 14, PlayerId = 9, Minute = 83 }, // Van Dijk
            // Match 15: Man City 2-1 Chelsea
            new() { MatchId = 15, PlayerId = 12, Minute = 26 }, // Haaland
            new() { MatchId = 15, PlayerId = 13, Minute = 58 }, // De Bruyne
            new() { MatchId = 15, PlayerId = 5, Minute = 75 }, // Palmer
            // Match 16: Arsenal 1-0 Tottenham
            new() { MatchId = 16, PlayerId = 1, Minute = 39, IsPenalty = true }, // Saka pen
        };
        db.Goals.AddRange(goals);
        db.SaveChanges();
    }
}

app.UseCors();
app.MapControllers();
app.Run();
