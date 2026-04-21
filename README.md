# TrainingCenter Web API

Aplikacja ASP.NET Core Web API do zarządzania salami szkoleniowymi i rezerwacjami.

## Uruchomienie

Domyślnie aplikacja startuje na:
- http://localhost:5000
- https://localhost:5001

Swagger UI dostępny na: https://localhost:5001/swagger

## Endpointy

### Sale (RoomsController)

| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | /api/rooms | Wszystkie sale (opcjonalne filtry: minCapacity, hasProjector, activeOnly) |
| GET | /api/rooms/{id} | Sala po ID |
| GET | /api/rooms/building/{buildingCode} | Sale z wybranego budynku |
| POST | /api/rooms | Dodaj nową salę |
| PUT | /api/rooms/{id} | Aktualizuj salę |
| DELETE | /api/rooms/{id} | Usuń salę |

### Rezerwacje (ReservationsController)

| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | /api/reservations | Wszystkie rezerwacje (opcjonalne filtry: date, status, roomId) |
| GET | /api/reservations/{id} | Rezerwacja po ID |
| POST | /api/reservations | Dodaj nową rezerwację |
| PUT | /api/reservations/{id} | Aktualizuj rezerwację |
| DELETE | /api/reservations/{id} | Usuń rezerwację |

## Przykładowe żądania Postman

### POST /api/rooms
```json
{
  "name": "Lab 204",
  "buildingCode": "B",
  "floor": 2,
  "capacity": 24,
  "hasProjector": true,
  "isActive": true
}
```

### POST /api/reservations
```json
{
  "roomId": 2,
  "organizerName": "Anna Kowalska",
  "topic": "Warsztaty z HTTP i REST",
  "date": "2026-05-10",
  "startTime": "10:00:00",
  "endTime": "12:30:00",
  "status": "confirmed"
}
```

## Statusy HTTP

| Kod | Znaczenie |
|-----|-----------|
| 200 | OK – poprawny odczyt lub aktualizacja |
| 201 | Created – zasób został utworzony |
| 204 | No Content – zasób usunięty |
| 400 | Bad Request – błędne dane wejściowe |
| 404 | Not Found – zasób nie istnieje |
| 409 | Conflict – kolizja czasowa lub istnieją powiązane rezerwacje |

## Reguły biznesowe

- Nie można dodać rezerwacji dla nieistniejącej sali
- Nie można dodać rezerwacji dla sali oznaczonej jako nieaktywna (`isActive: false`)
- Dwie rezerwacje tej samej sali w tym samym dniu nie mogą nakładać się czasowo (poza anulowanymi)
- Nie można usunąć sali, dla której istnieją przyszłe rezerwacje

## Dane startowe

Aplikacja uruchamia się z 5 salami i 6 rezerwacjami dostępnymi od razu bez konieczności ręcznego dodawania.
