# CoworkingBooking API

REST API do rezerwacji biurek i sal w przestrzeni coworkingowej.

![Scalar](docs/scalar.png)

## Technologie
.NET 11, ASP.NET Core Minimal API, Entity Framework Core, SQLite, xUnit, Scalar

## Funkcje
- rezerwacje z walidacją dat i stref czasowych (zapis w UTC)
- wykrywanie kolizji terminów (409 Conflict)
- cena liczona po stronie serwera i zapisywana z rezerwacją

## Endpointy
| Metoda | Adres | Opis |
|---|---|---|
| GET | /api/spaces | lista przestrzeni |
| POST | /api/bookings | nowa rezerwacja |
| GET | /api/bookings/{id} | szczegóły rezerwacji |

## Uruchomienie
```
dotnet tool install -g dotnet-ef
dotnet ef database update --project CoworkingBooking.Api
dotnet run --project CoworkingBooking.Api
```
Dokumentacja API: http://localhost:5121/scalar

## Testy
```
dotnet test
```
17 testów (xUnit, SQLite w pamięci). Pokrycie linii: BookingService 100%, całe API 69%.

## Znane ograniczenia i plany
- dwa równoczesne żądania mogą zarezerwować ten sam termin
- brak uwierzytelniania (`userId` przychodzi w żądaniu)
- brak limitu długości rezerwacji