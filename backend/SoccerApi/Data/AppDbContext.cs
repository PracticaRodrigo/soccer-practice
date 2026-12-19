using Microsoft.EntityFrameworkCore;
using SoccerApi.Models;
using System.Reflection.Emit;

namespace SoccerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<League> Leagues => Set<League>();
    public DbSet<Team> Teams => Set<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<League>().ToTable("League");
        modelBuilder.Entity<Team>().ToTable("Team");

        modelBuilder.Entity<League>()
            .HasMany(l => l.Teams)
            .WithMany(t => t.Leagues)
            .UsingEntity<Dictionary<string, object>>(
                "LeagueTeam",
                j => j.HasOne<Team>().WithMany().HasForeignKey("TeamId"),
                j => j.HasOne<League>().WithMany().HasForeignKey("LeagueId"));
    }
}