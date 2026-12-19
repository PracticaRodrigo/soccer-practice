using System.ComponentModel.DataAnnotations;

namespace SoccerApi.DTOs;

public class LeagueRequest
{
    [Required, MinLength(2), MaxLength(50)]
    public string Name { get; set; } = "";

    [Required, MinLength(2), MaxLength(50)]
    public string Country { get; set; } = "";

    [Required]
    public DateTime StartDate { get; set; } = DateTime.Now;

    [Required]
    public DateTime EndDate { get; set; } = DateTime.Now;

    public bool Enabled { get; set; } = true;
    public List<int> TeamIds { get; set; } = new();
}