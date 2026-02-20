using Microsoft.AspNetCore.Mvc;
using SoccerStats.Logic.Services;

namespace SoccerStats.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly StatsService _svc;
    public StatsController(StatsService svc) => _svc = svc;

    [HttpGet("league-table")] public async Task<IActionResult> GetLeagueTable() => Ok(await _svc.GetLeagueTable());
    [HttpGet("top-scorers")] public async Task<IActionResult> GetTopScorers() => Ok(await _svc.GetTopScorers());
    [HttpGet("player/{id}")] public async Task<IActionResult> GetPlayerStats(int id) { var s = await _svc.GetPlayerStats(id); return s == null ? NotFound() : Ok(s); }
}
