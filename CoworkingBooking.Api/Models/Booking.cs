namespace CoworkingBooking.Api.Models;

public class Booking
{
    public int Id { get; set; }
    public int SpaceId { get; set; }
    public Space? Space { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public decimal TotalPrice { get; set; }
}