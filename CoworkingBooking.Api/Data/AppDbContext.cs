using CoworkingBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Space> Spaces => Set<Space>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Space>().HasData(
            new Space { Id = 1, Name = "Desk A1", Type = SpaceType.Desk, Capacity = 1, PricePerHour = 10 },
            new Space { Id = 2, Name = "Room A1", Type = SpaceType.MeetingRoom, Capacity = 5, PricePerHour = 45 }
        );

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Jan Kowalski", Email = "jankowalski@gmail.com" }
        );

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(b => b.Start).HasConversion(
                 v => v,
                 v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            entity.Property(b => b.End).HasConversion(
                v => v,
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        });
    }
}