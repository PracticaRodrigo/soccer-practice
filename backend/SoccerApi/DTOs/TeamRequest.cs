using System.ComponentModel.DataAnnotations;

namespace SoccerApi.DTOs;

public class TeamRequest
{
    [Required, MinLength(2), MaxLength(50)]
    public string Name { get; set; } = "";

    [Required, MinLength(2), MaxLength(50)]
    public string Country { get; set; } = "";

    [Range(11, 22)]
    public int PlayersQuantity { get; set; }

    public bool Enabled { get; set; } = true;
    public List<int> LeagueIds { get; set; } = new();
}