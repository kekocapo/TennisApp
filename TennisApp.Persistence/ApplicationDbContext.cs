using Microsoft.EntityFrameworkCore;
using TennisApp.Domain;

namespace TennisApp.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Round> Rounds => Set<Round>();


    // Add other entities here as needed

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.User)
            .WithOne(u => u.Player)
            .HasForeignKey<Player>(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Fluent API configuration if needed
        modelBuilder.Entity<User>()
            .HasOne(u => u.Player)
            .WithOne(p => p.User)
            .HasForeignKey<Player>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TeamPlayer>(entity =>
        {
            entity.HasKey(tp => new { tp.TeamId, tp.PlayerId }); // composite key

            entity.HasOne(tp => tp.Team)
                  .WithMany(t => t.Players)
                  .HasForeignKey(tp => tp.TeamId);

            entity.HasOne(tp => tp.Player)
                  .WithMany(p => p.Teams)
                  .HasForeignKey(tp => tp.PlayerId);
        });


        modelBuilder.Entity<User>()
          .HasOne(u => u.Player)
          .WithOne(p => p.User)
          .HasForeignKey<Player>(p => p.UserId)
          .OnDelete(DeleteBehavior.Restrict);


        // Match - Round (Required)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.Round)
            .WithMany(r => r.Matches)
            .HasForeignKey(m => m.RoundId)
            .OnDelete(DeleteBehavior.Cascade);

        // Match - Player1 (optional)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.Player1)
            .WithMany()
            .HasForeignKey(m => m.Player1Id)
            .OnDelete(DeleteBehavior.Restrict);

        // Match - Player2 (optional)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.Player2)
            .WithMany()
            .HasForeignKey(m => m.Player2Id)
            .OnDelete(DeleteBehavior.Restrict);

        // Match - Team1 (optional)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.Team1)
            .WithMany()
            .HasForeignKey(m => m.Team1Id)
            .OnDelete(DeleteBehavior.Restrict);

        // Match - Team2 (optional)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.Team2)
            .WithMany()
            .HasForeignKey(m => m.Team2Id)
            .OnDelete(DeleteBehavior.Restrict);

        // Winner Player (optional)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.WinnerPlayer)
            .WithMany()
            .HasForeignKey(m => m.WinnerPlayerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Winner Team (optional)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.WinnerTeam)
            .WithMany()
            .HasForeignKey(m => m.WinnerTeamId)
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<Registration>().HasKey(r => new { r.PlayerId, r.TournamentId });

        modelBuilder.Entity<Registration>().Property(r => r.Seed)
               .IsRequired();

        modelBuilder.Entity<Registration>().Property(r => r.Points)
               .IsRequired();

        modelBuilder.Entity<Registration>().HasOne(r => r.Player)
               .WithMany(p => p.Registrations)
               .HasForeignKey(r => r.PlayerId);

        modelBuilder.Entity<Registration>().HasOne(r => r.Tournament)
               .WithMany(t => t.Registrations)
               .HasForeignKey(r => r.TournamentId);

        // Optional: apply configurations from assembly
        // modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Set UpdatedAt for modified entities of type BaseEntity
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Added)
            {
                // Optionally, you can set CreatedAt on new entities
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }
        }

        // Call the base method to actually save changes to the database
        return await base.SaveChangesAsync(cancellationToken);
    }
}
