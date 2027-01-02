using CoworkingBooking.Api.Data;
using CoworkingBooking.Api.Dtos;
using CoworkingBooking.Api.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/api/spaces", async (AppDbContext db) => await db.Spaces.ToListAsync());

app.MapPost("/api/bookings", async (CreateBookingRequest request, IBookingService service) =>
{
    var result = await service.CreateAsync(request);

    if (result.Error is { } error)
    {
        return error.Type switch
        {
            BookingErrorType.NotFound => Results.NotFound(error.Message),
            BookingErrorType.Conflict => Results.Conflict(error.Message),
            _ => Results.BadRequest(error.Message)
        };
    }

    return Results.Created($"/api/bookings/{result.Booking!.Id}", result.Booking);
});

app.MapGet("/api/bookings/{id:int}", async (int id, IBookingService service) =>
{
    var booking = await service.GetByIdAsync(id);

    if (booking == null)
    {
        return Results.NotFound("Booking with this ID does not exist.");
    }

    return Results.Ok(booking);

});

app.Run();
