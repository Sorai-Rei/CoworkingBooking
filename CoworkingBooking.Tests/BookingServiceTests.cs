using CoworkingBooking.Api.Data;
using CoworkingBooking.Api.Dtos;
using CoworkingBooking.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Tests;

public class BookingServiceTests
{
    private class TestClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
    }

    [Fact]
    public async Task CreateAsync_EndBeforeStart_ReturnsValidationError()
    {
        //Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        
        using var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        var service = new BookingService(db, new TestClock());
        var request = new CreateBookingRequest(
            Start: new DateTime(2027, 2, 1, 12, 0, 0, DateTimeKind.Utc),
            End: new DateTime(2027, 2, 1, 10, 0, 0, DateTimeKind.Utc),
            UserId: 1,
            SpaceId: 1
        );

        //Act
        var result = await service.CreateAsync(request);

        //Assert
        Assert.Null(result.Booking);
        Assert.Equal(BookingErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public async Task CreateAsync_OverlappingBooking_ReturnsConflict()
    {
        //Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        
        using var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        var service = new BookingService(db, new TestClock());
        var request = new CreateBookingRequest(
            Start: new DateTime(2027, 2, 1, 10, 0, 0, DateTimeKind.Utc),
            End: new DateTime(2027, 2, 1, 12, 0, 0, DateTimeKind.Utc),
            UserId: 1,
            SpaceId: 1
        );

        var request2 = new CreateBookingRequest(
            Start: new DateTime(2027, 2, 1, 11, 0, 0, DateTimeKind.Utc),
            End: new DateTime(2027, 2, 1, 13, 0, 0, DateTimeKind.Utc),
            UserId: 1,
            SpaceId: 1
        );

        var first = await service.CreateAsync(request);

        //Act
        var second = await service.CreateAsync(request2);

        //Assert
        Assert.Null(first.Error);
        Assert.Null(second.Booking);
        Assert.Equal(BookingErrorType.Conflict, second.Error?.Type);
    }
}