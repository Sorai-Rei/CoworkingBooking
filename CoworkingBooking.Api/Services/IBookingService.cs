using CoworkingBooking.Api.Dtos;

namespace CoworkingBooking.Api.Services;

public interface IBookingService
{
    Task<BookingResult> CreateAsync(CreateBookingRequest request);
    Task<BookingResponse?> GetByIdAsync(int id);
}