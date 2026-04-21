//using Microsoft.EntityFrameworkCore;
//using PaathGridSelfBackend.Entities;
//using PaathGridSelfBackend.Entities.MasterSetup;

//public class AdminDbContext : DbContext
//{
//    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }

//    // ── Your existing tables ──────────────────────────────
//    public DbSet<Gender> Genders { get; set; }
//    public DbSet<BloodGroup> BloodGroups { get; set; }
//    public DbSet<Salution> Salutions { get; set; }

//    // ── PaathGrid Admin tables ────────────────────────────
//    public DbSet<School> Schools { get; set; }
//    public DbSet<SchoolModule> SchoolModules { get; set; }
//    public DbSet<User> Users { get; set; }
//    public DbSet<UserPermission> UserPermissions { get; set; }
//    public DbSet<ClientBilling> ClientBillings { get; set; }

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        base.OnModelCreating(modelBuilder);

//        // ── MasterSetup schema (your existing) ───────────
//        modelBuilder.Entity<Gender>()
//            .ToTable("Gender", schema: "MasterSetup");
//        modelBuilder.Entity<BloodGroup>()
//            .ToTable("BloodGroup", schema: "MasterSetup");
//        modelBuilder.Entity<Salution>()
//            .ToTable("Salution", schema: "MasterSetup");

//        // ── Admin schema (new) ───────────────────────────
//        modelBuilder.Entity<School>(e =>
//        {
//            e.ToTable("School", schema: "Admin");
//            e.HasIndex(s => s.SchoolCode).IsUnique();
//            e.HasIndex(s => s.DatabaseId).IsUnique();
//            e.HasMany(s => s.SchoolModules)
//             .WithOne(m => m.School)
//             .HasForeignKey(m => m.SchoolId)
//             .OnDelete(DeleteBehavior.Cascade);
//            e.HasMany(s => s.Users)
//             .WithOne(u => u.School)
//             .HasForeignKey(u => u.SchoolId)
//             .OnDelete(DeleteBehavior.Restrict);
//        });

//        modelBuilder.Entity<SchoolModule>()
//            .ToTable("SchoolModule", schema: "Admin");

//        modelBuilder.Entity<User>(e =>
//        {
//            e.ToTable("User", schema: "Admin");
//            e.HasIndex(u => u.Email).IsUnique();
//            e.HasMany(u => u.Permissions)
//             .WithOne(p => p.User)
//             .HasForeignKey(p => p.UserId)
//             .OnDelete(DeleteBehavior.Cascade);
//        });

//        modelBuilder.Entity<UserPermission>(e =>
//        {
//            e.ToTable("UserPermission", schema: "Admin");
//            e.HasIndex(p => new { p.UserId, p.ModuleName, p.MenuName }).IsUnique();
//        });

//        modelBuilder.Entity<ClientBilling>()
//            .ToTable("ClientBilling", schema: "Admin");

//        // ── Seed SuperAdmin ───────────────────────────────
//        // Use a precomputed, static bcrypt hash for the seeded SuperAdmin password.
//        // Dynamic calls like BCrypt.HashPassword(...) would produce a different value each build
//        // and cause EF Core's PendingModelChangesWarning. The value below matches the
//        // password hash stored in the migrations so the model remains stable.
//        modelBuilder.Entity<User>().HasData(new User
//        {
//            Id = 1,
//            Email = "itprakash2056@gmail.com",
//            PasswordHash = "$2a$11$2XbrGVUpS/HOJ3JqzAt6qOxSOUYEfo3vzMA7wzP9VB8a3r1Zeyul.",
//            Role = UserRole.SuperAdmin,
//            FullName = "Super Admin",
//            SchoolId = null,
//            IsActive = true,
//            MustChangePassword = false,
//            CreatedBy = "SYSTEM",
//            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
//        });
//    }
//}

using Microsoft.EntityFrameworkCore;
using PaathGridSelfBackend.Entities;

public class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }

    // ── PaathGrid Admin tables ONLY ───────────────────────
    public DbSet<School> Schools { get; set; }
    public DbSet<SchoolModule> SchoolModules { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
    public DbSet<ClientBilling> ClientBillings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Admin schema ──────────────────────────────────
        modelBuilder.Entity<School>(e =>
        {
            e.ToTable("School", schema: "Admin");
            e.HasIndex(s => s.SchoolCode).IsUnique();
            e.HasIndex(s => s.DatabaseId).IsUnique();
            e.HasMany(s => s.SchoolModules)
             .WithOne(m => m.School)
             .HasForeignKey(m => m.SchoolId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasMany(s => s.Users)
             .WithOne(u => u.School)
             .HasForeignKey(u => u.SchoolId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SchoolModule>()
            .ToTable("SchoolModule", schema: "Admin");

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("User", schema: "Admin");
            e.HasIndex(u => u.Email).IsUnique();
            e.HasMany(u => u.Permissions)
             .WithOne(p => p.User)
             .HasForeignKey(p => p.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserPermission>(e =>
        {
            e.ToTable("UserPermission", schema: "Admin");
            e.HasIndex(p => new { p.UserId, p.ModuleName, p.MenuName }).IsUnique();
        });

        modelBuilder.Entity<ClientBilling>()
            .ToTable("ClientBilling", schema: "Admin");

        // ── Seed SuperAdmin (unchanged) ───────────────────
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Email = "itprakash2056@gmail.com",
            PasswordHash = "$2a$11$2XbrGVUpS/HOJ3JqzAt6qOxSOUYEfo3vzMA7wzP9VB8a3r1Zeyul.",
            Role = UserRole.SuperAdmin,
            FullName = "Super Admin",
            SchoolId = null,
            IsActive = true,
            MustChangePassword = false,
            CreatedBy = "SYSTEM",
            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}