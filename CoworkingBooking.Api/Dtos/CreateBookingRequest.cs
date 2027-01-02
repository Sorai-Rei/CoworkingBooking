namespace CoworkingBooking.Api.Dtos;

public record CreateBookingRequest(
    DateTime Start,
    DateTime End,
    int UserId,
    int SpaceId
);