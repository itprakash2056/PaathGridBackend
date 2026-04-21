using Microsoft.EntityFrameworkCore;
using PaathGridSelfBackend.Entities.MasterSetup;

public class TenantDbContext : DbContext
{
    public TenantDbContext(DbContextOptions<TenantDbContext> options)
        : base(options) { }

    public DbSet<Gender> Genders { get; set; }
    public DbSet<BloodGroup> BloodGroups { get; set; }
    public DbSet<Salution> Salutions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Gender>()
            .ToTable("Gender", schema: "MasterSetup");
        modelBuilder.Entity<BloodGroup>()
            .ToTable("BloodGroup", schema: "MasterSetup");
        modelBuilder.Entity<Salution>()
            .ToTable("Salution", schema: "MasterSetup");
    }
}