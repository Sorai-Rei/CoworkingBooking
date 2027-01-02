# CoworkingBooking API

[Polska wersja](README.pl.md)

REST API for booking desks and meeting rooms in a coworking space.

![Scalar](docs/Scalar.png)

## Tech stack
C#, .NET 11, ASP.NET Core Minimal API, Entity Framework Core, SQLite, xUnit, Scalar

## Features
- date and time zone validation (stored as UTC)
- overlapping booking detection (409 Conflict)
- price calculated on the server and saved with the booking

## Endpoints
| Method | URL | Description |
|---|---|---|
| GET | /api/spaces | list spaces |
| POST | /api/bookings | create a booking |
| GET | /api/bookings/{id} | booking details |

## Getting started
Requires the .NET 11 SDK.
```
dotnet tool install -g dotnet-ef
dotnet ef database update --project CoworkingBooking.Api
dotnet run --project CoworkingBooking.Api
```
API reference: http://localhost:5121/scalar

## Tests
```
dotnet test
```
17 tests (xUnit, in-memory SQLite). Line coverage: BookingService 100%, whole API 69%.

## Known limitations
- two simultaneous requests could book the same slot
- no authentication (`userId` is sent in the request)
- no maximum booking duration