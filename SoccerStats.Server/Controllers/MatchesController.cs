using Microsoft.AspNetCore.Mvc;
using SoccerStats.Database.Entities;
using SoccerStats.Logic.Services;

namespace SoccerStats.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly MatchService _svc;
    public MatchesController(MatchService svc) => _svc = svc;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _svc.GetAll());
    [HttpGet("team/{teamId}")] public async Task<IActionResult> GetByTeam(int teamId) => Ok(await _svc.GetByTeam(teamId));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) { var m = await _svc.GetById(id); return m == null ? NotFound() : Ok(m); }
    [HttpPost] public async Task<IActionResult> Create(Match match) => Ok(await _svc.Create(match));
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, Match match) { match.Id = id; await _svc.Update(match); return NoContent(); }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.Delete(id); return NoContent(); }
    [HttpGet("recent")] public async Task<IActionResult> GetRecent() => Ok(await _svc.GetRecentResults());
}
