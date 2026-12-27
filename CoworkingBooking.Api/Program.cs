using CoworkingBooking.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var spaces = new List<Space>
{
  new() {Id = 1, Name = "Desk A1", Type = SpaceType.Desk, Capacity = 1, PricePerHour = 10},
  new() {Id = 2, Name = "Room A1", Type = SpaceType.MeetingRoom, Capacity = 5, PricePerHour = 45}  
};

app.MapGet("/api/spaces", () => spaces);

app.Run();
