using CoworkingBooking.Api.Data;
using CoworkingBooking.Api.Dtos;
using CoworkingBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Api.Services;

public class BookingService(AppDbContext db, TimeProvider clock) : IBookingService
{
    public async Task<BookingResult> CreateAsync(CreateBookingRequest request)
    {
        if (request.Start == default || request.End == default)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.Validation, "Start and End are required."));
        }

        if (request.Start.Kind == DateTimeKind.Unspecified || request.End.Kind == DateTimeKind.Unspecified)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.Validation, "Start and End must include a time zone, e.g. 2027-02-01T10:00:00Z."));
        }

        var startUtc = request.Start.ToUniversalTime();
        var endUtc = request.End.ToUniversalTime();

        if (endUtc <= startUtc)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.Validation, "Date of end must be after start."));
        }

        if (startUtc < clock.GetUtcNow().UtcDateTime)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.Validation, "Time of start cannot be in the past."));
        }

        var space = await db.Spaces.FindAsync(request.SpaceId);
        if (space == null)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.NotFound, "Space with this ID does not exist."));
        }

        var user = await db.Users.FindAsync(request.UserId);
        if (user == null)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.NotFound, "User with this ID does not exist."));
        }

        var hasCollision = await db.Bookings.AnyAsync(b => b.SpaceId == request.SpaceId && !(endUtc <= b.Start || startUtc >= b.End));

        if (hasCollision)
        {
            return new BookingResult(null, new BookingError(BookingErrorType.Conflict, "This space is already booked for the selected time."));
        }

        var hours = (decimal)(endUtc - startUtc).TotalHours;
        var totalPrice = Math.Round(hours * space.PricePerHour, 2);

        var booking = new Booking
        {
            Start = startUtc,
            End = endUtc,
            UserId = request.UserId,
            SpaceId = request.SpaceId,
            TotalPrice = totalPrice
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        var response = new BookingResponse(
            Id: booking.Id,
            UserId: user.Id,
            UserName: user.Name,
            SpaceId: space.Id,
            SpaceType: space.Type,
            SpaceName: space.Name,
            Start: startUtc,
            End: endUtc,
            TotalPrice: booking.TotalPrice
        );


        return new BookingResult(response, null);
    }

    public async Task<BookingResponse?> GetByIdAsync(int id)
    {
        return await db.Bookings
            .Where(b => b.Id == id)
            .Select(b => new BookingResponse(
                b.Id,
                b.UserId,
                b.User!.Name,
                b.SpaceId,
                b.Space!.Type,
                b.Space!.Name,
                b.Start,
                b.End,
                b.TotalPrice))
            .FirstOrDefaultAsync();
    }
}