using Microsoft.EntityFrameworkCore;
using UserJournal.Models;

namespace UserJournal.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Node> Nodes => Set<Node>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Node>(e =>
        {
            e.HasKey(n => n.Id);
            e.Property(n => n.Name).IsRequired().HasMaxLength(256);
            e.Property(n => n.TreeName).IsRequired().HasMaxLength(256);

            e.HasOne(n => n.Parent)
             .WithMany(n => n.Children)
             .HasForeignKey(n => n.ParentId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(n => new { n.TreeName, n.ParentId, n.Name }).IsUnique();
        });

        modelBuilder.Entity<JournalEntry>(e =>
        {
            e.HasKey(j => j.Id);
            e.Property(j => j.Text).IsRequired();
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Code).IsUnique();
            e.Property(u => u.Code).IsRequired().HasMaxLength(512);
        });
    }
}
