using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Models;

namespace TrainingCenter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    // GET /api/rooms
    // GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = DataStore.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }

    // GET /api/rooms/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
            return NotFound(new { message = $"Sala o id {id} nie istnieje." });

        return Ok(room);
    }

    // GET /api/rooms/building/{buildingCode}
    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    // POST /api/rooms
    [HttpPost]
    public ActionResult<Room> Create([FromBody] Room room)
    {
        room.Id = DataStore.NextRoomId();
        DataStore.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    // PUT /api/rooms/{id}
    [HttpPut("{id:int}")]
    public ActionResult<Room> Update(int id, [FromBody] Room updated)
    {
        var existing = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Sala o id {id} nie istnieje." });

        existing.Name = updated.Name;
        existing.BuildingCode = updated.BuildingCode;
        existing.Floor = updated.Floor;
        existing.Capacity = updated.Capacity;
        existing.HasProjector = updated.HasProjector;
        existing.IsActive = updated.IsActive;

        return Ok(existing);
    }

    // DELETE /api/rooms/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
            return NotFound(new { message = $"Sala o id {id} nie istnieje." });

        var today = DateOnly.FromDateTime(DateTime.Today);
        var hasFutureReservations = DataStore.Reservations
            .Any(res => res.RoomId == id && res.Date >= today);

        if (hasFutureReservations)
            return Conflict(new { message = "Nie można usunąć sali, ponieważ posiada przyszłe rezerwacje." });

        DataStore.Rooms.Remove(room);
        return NoContent();
    }
}
