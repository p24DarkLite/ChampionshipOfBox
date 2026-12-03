using ChampionshipOfBox.Models;
using Microsoft.EntityFrameworkCore;

namespace ChampionshipOfBox.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Boxer> Boxers => Set<Boxer>();
    public DbSet<Battle> Battles => Set<Battle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Battle>()
            .HasOne(b => b.WinnerBoxer)
            .WithMany(b => b.WonBattles)
            .HasForeignKey(b => b.WinnerBoxerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Battle>()
            .HasOne(b => b.LoserBoxer)
            .WithMany(b => b.LostBattles)
            .HasForeignKey(b => b.LoserBoxerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}