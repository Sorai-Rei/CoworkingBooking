using CoworkingBooking.Api.Models;
namespace CoworkingBooking.Api.Dtos;

public record BookingResponse(
    int Id,
    int UserId,
    string UserName,
    int SpaceId,
    SpaceType SpaceType,
    string SpaceName,
    DateTime Start,
    DateTime End,
    decimal TotalPrice
);

