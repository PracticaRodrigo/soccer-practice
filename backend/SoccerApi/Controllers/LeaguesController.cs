using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoccerApi.Data;
using SoccerApi.DTOs;
using SoccerApi.Models;

namespace SoccerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaguesController : ControllerBase
{
    private readonly AppDbContext _db;
    public LeaguesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _db.Leagues.Include(l => l.Teams)
            .Select(l => new
            {
                l.Id,
                l.Name,
                l.Country,
                l.StartDate,
                l.EndDate,
                l.Enabled,
                TeamIds = l.Teams.Select(t => t.Id)
            })
            .ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Leagues.Include(l => l.Teams)
            .Where(l => l.Id == id)
            .Select(l => new
            {
                l.Id,
                l.Name,
                l.Country,
                l.StartDate,
                l.EndDate,
                l.Enabled,
                TeamIds = l.Teams.Select(t => t.Id)
            })
            .FirstOrDefaultAsync();
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(LeagueRequest req)
    {
        if (req.StartDate > req.EndDate) return BadRequest("Fecha invalida");

        var entity = new League
        {
            Name = req.Name.Trim(),
            Country = req.Country.Trim(),
            StartDate = req.StartDate,
            EndDate = req.EndDate,
            Enabled = req.Enabled,
            Teams = await _db.Teams.Where(t => req.TeamIds.Contains(t.Id)).ToListAsync()
        };

        _db.Leagues.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LeagueRequest req)
    {
        if (req.StartDate > req.EndDate) return BadRequest("Fecha invalida");

        var entity = await _db.Leagues.Include(l => l.Teams).FirstOrDefaultAsync(l => l.Id == id);
        if (entity is null) return NotFound();

        entity.Name = req.Name.Trim();
        entity.Country = req.Country.Trim();
        entity.StartDate = req.StartDate;
        entity.EndDate = req.EndDate;
        entity.Enabled = req.Enabled;
        entity.Teams = await _db.Teams.Where(t => req.TeamIds.Contains(t.Id)).ToListAsync();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Leagues.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Leagues.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}