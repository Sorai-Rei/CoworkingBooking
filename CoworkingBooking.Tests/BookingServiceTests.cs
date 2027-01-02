using CoworkingBooking.Api.Data;
using CoworkingBooking.Api.Dtos;
using CoworkingBooking.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Tests;

public class BookingServiceTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly AppDbContext _db;
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new BookingService(_db, new TestClock());
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private static CreateBookingRequest Request(int startHour, int endHour) => new(
            Start: new DateTime(2027, 2, 1, startHour, 0, 0, DateTimeKind.Utc),
            End: new DateTime(2027, 2, 1, endHour, 0, 0, DateTimeKind.Utc),
            UserId: 1,
            SpaceId: 1
    );

    private class TestClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
    }

    [Fact]
    public async Task CreateAsync_EndBeforeStart_ReturnsValidationError()
    {
        var result = await _service.CreateAsync(Request(12, 10));

        Assert.Null(result.Booking);
        Assert.Equal(BookingErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public async Task CreateAsync_StartInPast_ReturnsValidationError()
    {
        var request = Request(10, 12) with
        {
            Start = new DateTime(2020, 2, 1, 10, 0, 0, DateTimeKind.Utc),
            End = new DateTime(2020, 2, 1, 12, 0, 0, DateTimeKind.Utc)
        };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Booking);
        Assert.Equal(BookingErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public async Task CreateAsync_EmptyStart_ReturnsValidationError()
    {
        var request = Request(10, 12) with { Start = default };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Booking);
        Assert.Equal("Start and End are required.", result.Error?.Message);

    }

    [Fact]
    public async Task CreateAsync_EmptyEnd_ReturnsValidationError()
    {
        var request = Request(10, 12) with { End = default };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Booking);
        Assert.Equal("Start and End are required.", result.Error?.Message);

    }

    [Fact]
    public async Task CreateAsync_UnspecifiedTimeZone_ReturnsValidationError()
    {
        var request = Request(10, 12) with
        {
            Start = new DateTime(2027, 2, 1, 10, 0, 0, DateTimeKind.Unspecified),
            End = new DateTime(2027, 2, 1, 12, 0, 0, DateTimeKind.Unspecified)
        };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Booking);
        Assert.Equal("Start and End must include a time zone, e.g. 2027-02-01T10:00:00Z.", result.Error?.Message);

    }

    [Fact]
    public async Task CreateAsync_SpaceUnknown_ReturnsNotFoundError()
    {
        var request = Request(10, 12) with { SpaceId = 999 };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Booking);
        Assert.Equal(BookingErrorType.NotFound, result.Error?.Type);
    }

    [Fact]
    public async Task CreateAsync_UserUnknown_ReturnsNotFoundError()
    {
        var request = Request(10, 12) with { UserId = 999 };

        var result = await _service.CreateAsync(request);

        Assert.Null(result.Booking);
        Assert.Equal(BookingErrorType.NotFound, result.Error?.Type);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingBooking_ReturnsBooking()
    {
        var created = await _service.CreateAsync(Request(10, 12));

        var booking = await _service.GetByIdAsync(created.Booking!.Id);

        Assert.Equal(created.Booking, booking);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        var booking = await _service.GetByIdAsync(999);

        Assert.Null(booking);
    }

    [Fact]
    public async Task CreateAsync_NinetyMinutes_CalculatesTotalPrice()
    {
        var request = Request(10, 12) with
        {
            End = new DateTime(2027, 2, 1, 11, 30, 0, DateTimeKind.Utc),
            SpaceId = 2
        };

        var result = await _service.CreateAsync(request);

        Assert.Equal(67.5m, result.Booking?.TotalPrice);
    }

    [Theory]
    [InlineData(11, 13, true)]
    [InlineData(12, 13, false)]
    [InlineData(9, 11, true)]
    [InlineData(10, 11, true)]
    [InlineData(10, 12, true)]
    [InlineData(9, 13, true)]
    [InlineData(8, 10, false)]

    public async Task CreateAsync_SecondBooking_DetectsCollision(int startHour, int endHour, bool expectsConflict)
    {
        var first = await _service.CreateAsync(Request(10, 12));
        var second = await _service.CreateAsync(Request(startHour, endHour));

        Assert.Null(first.Error);

        if (expectsConflict)
        {
            Assert.Null(second.Booking);
            Assert.Equal(BookingErrorType.Conflict, second.Error?.Type);
        }
        else
        {
            Assert.Null(second.Error);
        }
    }
}