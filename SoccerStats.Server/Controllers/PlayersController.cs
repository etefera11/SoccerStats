using Microsoft.AspNetCore.Mvc;
using SoccerStats.Database.Entities;
using SoccerStats.Logic.Services;

namespace SoccerStats.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly PlayerService _svc;
    public PlayersController(PlayerService svc) => _svc = svc;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _svc.GetAll());
    [HttpGet("team/{teamId}")] public async Task<IActionResult> GetByTeam(int teamId) => Ok(await _svc.GetByTeam(teamId));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) { var p = await _svc.GetById(id); return p == null ? NotFound() : Ok(p); }
    [HttpPost] public async Task<IActionResult> Create(Player player) => Ok(await _svc.Create(player));
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, Player player) { player.Id = id; await _svc.Update(player); return NoContent(); }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.Delete(id); return NoContent(); }
    [HttpGet("top-scorers")] public async Task<IActionResult> GetTopScorers() => Ok(await _svc.GetTopScorers());
}
