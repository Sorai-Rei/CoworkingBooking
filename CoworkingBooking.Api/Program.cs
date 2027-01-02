using CoworkingBooking.Api.Models;
using CoworkingBooking.Api.Data;
using CoworkingBooking.Api.Dtos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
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

  if (await db.Spaces.FindAsync(request.SpaceId) == null)
  {
    return Results.NotFound("Space with this ID does not exist.");
  }

  if (await db.Users.FindAsync(request.UserId) == null)
  {
    return Results.NotFound("User with this ID does not exist.");
  }

  var booking = new Booking
  {
    Start = request.Start,
    End = request.End,
    UserId = request.UserId,
    SpaceId = request.SpaceId
  };
  db.Bookings.Add(booking);
  await db.SaveChangesAsync();

  return Results.Created($"/api/bookings/{booking.Id}", booking);
});

app.MapGet("/api/bookings/{id}", async (int id, AppDbContext db) =>
{
  var booking = await db.Bookings.FindAsync(id);

  if (booking == null)
  {
    return Results.NotFound("Booking with this ID does not exist.");
  }

  return Results.Ok(booking);

});

app.Run();
