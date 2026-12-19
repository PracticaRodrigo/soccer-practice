using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoccerApi.Data;
using SoccerApi.DTOs;
using SoccerApi.Models;

namespace SoccerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TeamsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _db.Teams.Include(t => t.Leagues)
            .Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.PlayersQuantity,
                t.Enabled,
                LeagueIds = t.Leagues.Select(l => l.Id)
            })
            .ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Teams.Include(t => t.Leagues)
            .Where(t => t.Id == id)
            .Select(t => new
            {
                t.Id,
                t.Name,
                t.Country,
                t.PlayersQuantity,
                t.Enabled,
                LeagueIds = t.Leagues.Select(l => l.Id)
            })
            .FirstOrDefaultAsync();
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TeamRequest req)
    {
        var entity = new Team
        {
            Name = req.Name.Trim(),
            Country = req.Country.Trim(),
            PlayersQuantity = req.PlayersQuantity,
            Enabled = req.Enabled,
            Leagues = await _db.Leagues.Where(l => req.LeagueIds.Contains(l.Id)).ToListAsync()
        };

        _db.Teams.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeamRequest req)
    {
        var entity = await _db.Teams.Include(t => t.Leagues).FirstOrDefaultAsync(t => t.Id == id);
        if (entity is null) return NotFound();

        entity.Name = req.Name.Trim();
        entity.Country = req.Country.Trim();
        entity.PlayersQuantity = req.PlayersQuantity;
        entity.Enabled = req.Enabled;
        entity.Leagues = await _db.Leagues.Where(l => req.LeagueIds.Contains(l.Id)).ToListAsync();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Teams.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Teams.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}