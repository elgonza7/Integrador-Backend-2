using Integrador.Models;
using Microsoft.EntityFrameworkCore;

namespace Integrador.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Score> Scores => Set<Score>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Score>(entity =>
        {
            entity.HasKey(e => e.ScoreId);
            entity.Property(e => e.PlayerName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Faction)
                .IsRequired()
                .HasMaxLength(50);
                
            entity.Property(e => e.Points)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.Level)
                .IsRequired()
                .HasDefaultValue(1);

            entity.Property(e => e.Date)
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Scores_Points_NonNegative", "Points >= 0");
                t.HasCheckConstraint("CK_Scores_Level_Min1", "Level >= 1");
            });

            // Index for faster lookups by player name and faction
            entity.HasIndex(e => e.PlayerName);
            entity.HasIndex(e => e.Faction);
        });
    }
}