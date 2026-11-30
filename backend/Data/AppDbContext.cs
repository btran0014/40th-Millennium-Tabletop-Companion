using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<User> Users => Set<User>();
        public DbSet<Faction> Factions => Set<Faction>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<Weapon> Weapons => Set<Weapon>();
        public DbSet<ArmyList> ArmyLists => Set<ArmyList>();
        public DbSet<ArmyListUnit> ArmyListUnits => Set<ArmyListUnit>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Faction>()
                .HasIndex(f => f.Name)
                .IsUnique();

            modelBuilder.Entity<Faction>()
                .HasIndex(f => f.ExternalSlug)
                .IsUnique();

            modelBuilder.Entity<Unit>()
                .HasIndex(u => u.ExternalSlug)
                .IsUnique();

            // Prevent deleting a Faction or Unit if saved ArmyLists still reference them
            modelBuilder.Entity<ArmyList>()
                .HasOne(al => al.Faction)
                .WithMany(f => f.ArmyLists)
                .HasForeignKey(al => al.FactionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ArmyListUnit>()
                .HasOne(alu => alu.Unit)
                .WithMany()
                .HasForeignKey(alu => alu.UnitId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}