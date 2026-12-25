using FarmRent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmRent.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Each DbSet becomes a table
    public DbSet<User> Users => Set<User>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Two users cannot have the same email
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // Equipment -> Owner (a user who owns equipment cannot be deleted)
        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.Owner)
            .WithMany()
            .HasForeignKey(e => e.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> Equipment (deleting equipment also deletes its old bookings)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Equipment)
            .WithMany()
            .HasForeignKey(b => b.EquipmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Booking -> Farmer
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Farmer)
            .WithMany()
            .HasForeignKey(b => b.FarmerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
