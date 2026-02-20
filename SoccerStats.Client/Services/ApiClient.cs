using System.Net.Http.Json;
using SoccerStats.Database.Entities;
using SoccerStats.Logic.DTOs;

namespace SoccerStats.Client.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    public ApiClient(HttpClient http) => _http = http;

    public Task<List<Team>?> GetTeams() => _http.GetFromJsonAsync<List<Team>>("api/teams");
    public Task<Team?> GetTeam(int id) => _http.GetFromJsonAsync<Team>($"api/teams/{id}");
    public Task<List<Player>?> GetPlayers() => _http.GetFromJsonAsync<List<Player>>("api/players");
    public Task<List<Player>?> GetPlayersByTeam(int teamId) => _http.GetFromJsonAsync<List<Player>>($"api/players/team/{teamId}");
    public Task<Player?> GetPlayer(int id) => _http.GetFromJsonAsync<Player>($"api/players/{id}");
    public Task<List<Match>?> GetMatches() => _http.GetFromJsonAsync<List<Match>>("api/matches");
    public Task<List<Match>?> GetMatchesByTeam(int teamId) => _http.GetFromJsonAsync<List<Match>>($"api/matches/team/{teamId}");
    public Task<Match?> GetMatch(int id) => _http.GetFromJsonAsync<Match>($"api/matches/{id}");
    public Task<List<Match>?> GetRecentMatches() => _http.GetFromJsonAsync<List<Match>>("api/matches/recent");
    public Task<List<LeagueTableEntry>?> GetLeagueTable() => _http.GetFromJsonAsync<List<LeagueTableEntry>>("api/stats/league-table");
    public Task<List<TopScorerDto>?> GetTopScorers() => _http.GetFromJsonAsync<List<TopScorerDto>>("api/stats/top-scorers");
    public Task<PlayerStatsDto?> GetPlayerStats(int id) => _http.GetFromJsonAsync<PlayerStatsDto>($"api/stats/player/{id}");
}
