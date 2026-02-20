using Microsoft.AspNetCore.Mvc;
using SoccerStats.Database.Entities;
using SoccerStats.Logic.Services;

namespace SoccerStats.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly TeamService _svc;
    public TeamsController(TeamService svc) => _svc = svc;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _svc.GetAll());
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) { var t = await _svc.GetById(id); return t == null ? NotFound() : Ok(t); }
    [HttpPost] public async Task<IActionResult> Create(Team team) => Ok(await _svc.Create(team));
    [HttpPut("{id}")] public async Task<IActionResult> Update(int id, Team team) { team.Id = id; await _svc.Update(team); return NoContent(); }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _svc.Delete(id); return NoContent(); }
}
