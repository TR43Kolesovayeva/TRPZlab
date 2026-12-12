using Microsoft.EntityFrameworkCore;
using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.EF;

public class NPPAccessControlContext : DbContext
{
    public DbSet<Person> Persons { get; set; }
    public DbSet<Pass> Passes { get; set; }
    public DbSet<AccessZone> AccessZones { get; set; }
    public DbSet<AccessRecord> AccessRecords { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<PassAccessZone> PassAccessZones { get; set; }

    public NPPAccessControlContext(
        DbContextOptions<NPPAccessControlContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>().ToTable("Persons");
        modelBuilder.Entity<Person>().HasKey(x => x.PersonId);

        modelBuilder.Entity<Pass>().ToTable("Passes");
        modelBuilder.Entity<Pass>().HasKey(x => x.PassId);

        modelBuilder.Entity<AccessZone>().ToTable("AccessZones");
        modelBuilder.Entity<AccessZone>().HasKey(x => x.ZoneId);

        modelBuilder.Entity<AccessRecord>().ToTable("AccessRecords");
        modelBuilder.Entity<AccessRecord>().HasKey(x => x.RecordId);

        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<User>().HasKey(x => x.UserId);

        modelBuilder.Entity<PassAccessZone>().ToTable("PassAccessZones");

        modelBuilder.Entity<PassAccessZone>()
            .HasKey(x => new { x.PassId, x.ZoneId });

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Username)
            .IsUnique();
    }
}