using CoworkingBooking.Api.Dtos;

namespace CoworkingBooking.Api.Services;

public enum BookingErrorType { Validation, NotFound, Conflict };

public record BookingError(BookingErrorType Type, string Message);

public record BookingResult(BookingResponse? Booking, BookingError? Error);