using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Models;

namespace TrainingCenter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    // GET /api/reservations
    // GET /api/reservations?date=2026-05-10&status=confirmed&roomId=2
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    // GET /api/reservations/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
            return NotFound(new { message = $"Rezerwacja o id {id} nie istnieje." });

        return Ok(reservation);
    }

    // POST /api/reservations
    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        // Reguła: sala musi istnieć
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound(new { message = $"Sala o id {reservation.RoomId} nie istnieje." });

        // Reguła: sala musi być aktywna
        if (!room.IsActive)
            return BadRequest(new { message = "Nie można dodać rezerwacji dla nieaktywnej sali." });

        // Reguła: brak kolizji czasowej tego samego dnia dla tej samej sali
        var conflict = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime < r.EndTime);

        if (conflict)
            return Conflict(new { message = "Rezerwacja koliduje czasowo z istniejącą rezerwacją tej sali w tym dniu." });

        reservation.Id = DataStore.NextReservationId();
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    // PUT /api/reservations/{id}
    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation updated)
    {
        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Rezerwacja o id {id} nie istnieje." });

        // Reguła: sala musi istnieć
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == updated.RoomId);
        if (room is null)
            return NotFound(new { message = $"Sala o id {updated.RoomId} nie istnieje." });

        // Reguła: sala musi być aktywna
        if (!room.IsActive)
            return BadRequest(new { message = "Nie można rezerwować nieaktywnej sali." });

        // Reguła: kolizja czasowa (pomijamy bieżącą rezerwację)
        var conflict = DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updated.RoomId &&
            r.Date == updated.Date &&
            r.Status != "cancelled" &&
            r.StartTime < updated.EndTime &&
            updated.StartTime < r.EndTime);

        if (conflict)
            return Conflict(new { message = "Zaktualizowana rezerwacja koliduje czasowo z istniejącą rezerwacją tej sali." });

        existing.RoomId = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic = updated.Topic;
        existing.Date = updated.Date;
        existing.StartTime = updated.StartTime;
        existing.EndTime = updated.EndTime;
        existing.Status = updated.Status;

        return Ok(existing);
    }

    // DELETE /api/reservations/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
            return NotFound(new { message = $"Rezerwacja o id {id} nie istnieje." });

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }
}
