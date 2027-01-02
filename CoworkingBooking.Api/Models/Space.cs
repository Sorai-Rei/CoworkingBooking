namespace CoworkingBooking.Api.Models;

public enum SpaceType { Desk, MeetingRoom, PrivateOffice }

public class Space
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SpaceType Type { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerHour { get; set; }
}