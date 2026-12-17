using Football_Betting.Models;
using Microsoft.EntityFrameworkCore;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<Town> Towns { get; set; }
    public DbSet<Color> Colors { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<PlayerStatistics> PlayerStatistics { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<Bet> Bets { get; set; }
    public DbSet<User> Users { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=StudentSystemDb;User Id=sa;Password=Strong!Password123;TrustServerCertificate=True;");
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerStatistics>()
            .HasKey(ps => new { ps.GameId, ps.PlayerId });

        modelBuilder.Entity<Town>()
            .HasOne(t => t.Country)
            .WithMany(c => c.Towns)
            .HasForeignKey(t => t.CountryId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.Town)
            .WithMany(town => town.Teams)
            .HasForeignKey(t => t.TownId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.PrimaryKitColor)
            .WithMany()
            .HasForeignKey(t => t.PrimaryKitColorId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.SecondaryKitColor)
            .WithMany()
            .HasForeignKey(t => t.SecondaryKitColorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Team)
            .WithMany(t => t.Players)
            .HasForeignKey(p => p.TeamId);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Position)
            .WithMany(position => position.Players)
            .HasForeignKey(p => p.PositionId);

        modelBuilder.Entity<Game>()
            .HasOne(g => g.HomeTeam)
            .WithMany(t => t.HomeGames)
            .HasForeignKey(g => g.HomeTeamId);

        modelBuilder.Entity<Game>()
            .HasOne(g => g.AwayTeam)
            .WithMany(t => t.AwayGames)
            .HasForeignKey(g => g.AwayTeamId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<PlayerStatistics>()
            .HasOne(ps => ps.Game)
            .WithMany(g => g.PlayerStatistics)
            .HasForeignKey(ps => ps.GameId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<PlayerStatistics>()
            .HasOne(ps => ps.Player)
            .WithMany(p => p.PlayerStatistics)
            .HasForeignKey(ps => ps.PlayerId);

        modelBuilder.Entity<Bet>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bets)
            .HasForeignKey(b => b.UserId);

        modelBuilder.Entity<Bet>()
            .HasOne(b => b.Game)
            .WithMany(g => g.Bets)
            .HasForeignKey(b => b.GameId);
    }

    }
