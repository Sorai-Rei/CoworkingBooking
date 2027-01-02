using CoworkingBooking.Api.Models;
using CoworkingBooking.Api.Data;
using CoworkingBooking.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/spaces", async (AppDbContext db) => await db.Spaces.ToListAsync());

app.MapPost("/api/bookings", async (CreateBookingRequest request, AppDbContext db) =>
{
  if (request.End <= request.Start)
  {
    return Results.BadRequest("Date of end must be after start.");
  }
  //TODO: request.Start needs to be changed to utc always
  //also need to add logic what if somebody dont add time format
  if (request.Start < DateTime.UtcNow)
  {
    return Results.BadRequest("Time of start cannot be in the past.");
  }

  var space = await db.Spaces.FindAsync(request.SpaceId);
  if (space == null)
  {
    return Results.NotFound("Space with this ID does not exist.");
  }

  var user = await db.Users.FindAsync(request.UserId);
  if (user == null)
  {
    return Results.NotFound("User with this ID does not exist.");
  }

  var booking = new Booking
  {
    Start = request.Start,
    End = request.End,
    UserId  = request.UserId,
    SpaceId = request.SpaceId
  };

  db.Bookings.Add(booking);
  await db.SaveChangesAsync();

  var response = new BookingResponse(
    Id:        booking.Id,
    UserId:    user.Id,
    UserName:  user.Name,
    SpaceId:   space.Id,
    SpaceType: space.Type,
    SpaceName: space.Name,
    Start:     request.Start,
    End:       request.End
  );


  return Results.Created($"/api/bookings/{booking.Id}", response);
});

app.MapGet("/api/bookings/{id}", async (int id, AppDbContext db) =>
{
  var booking = await db.Bookings
    .Where(b => b.Id == id)
    .Select(b => new BookingResponse(
      b.Id,
      b.UserId,
      b.User!.Name,
      b.SpaceId,
      b.Space!.Type,
      b.Space!.Name,
      b.Start,
      b.End
    ))
    .FirstOrDefaultAsync();

  if (booking == null)
  {
    return Results.NotFound("Booking with this ID does not exist.");
  }

  return Results.Ok(booking);

});

app.Run();
