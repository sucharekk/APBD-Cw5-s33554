using Microsoft.AspNetCore.Mvc;
using WEB_ALPHA.Models;

namespace WEB_ALPHA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    public static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Planowanie Sprintu", Date = new DateTime(2026, 05, 10), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(10, 30, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Prezentacja dla klienta", Date = new DateTime(2026, 05, 10), StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(13, 0, 0), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Marek Wiśniewski", Topic = "Rekrutacja Junior .NET", Date = new DateTime(2026, 05, 11), StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "planned" },
        new Reservation { Id = 4, RoomId = 4, OrganizerName = "Zespół HR", Topic = "Szkolenie BHP", Date = new DateTime(2026, 05, 12), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0), Status = "confirmed" },
        new Reservation { Id = 5, RoomId = 1, OrganizerName = "Katarzyna Zielińska", Topic = "Daily Standup", Date = new DateTime(2026, 05, 11), StartTime = new TimeSpan(9, 15, 0), EndTime = new TimeSpan(9, 30, 0), Status = "confirmed" },
        new Reservation { Id = 6, RoomId = 5, OrganizerName = "Piotr Wójcik", Topic = "Burza mózgów - UX", Date = new DateTime(2026, 05, 13), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Status = "planned" },
        new Reservation { Id = 7, RoomId = 8, OrganizerName = "Zarząd", Topic = "Podsumowanie Kwartalne", Date = new DateTime(2026, 05, 14), StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "confirmed" },
        new Reservation { Id = 8, RoomId = 6, OrganizerName = "Tomasz Mazur", Topic = "Warsztaty Agile", Date = new DateTime(2026, 05, 15), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), Status = "cancelled" },
        new Reservation { Id = 9, RoomId = 10, OrganizerName = "Integracja", Topic = "Turniej Piłkarzyków", Date = new DateTime(2026, 05, 15), StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(18, 0, 0), Status = "planned" },
        new Reservation { Id = 10, RoomId = 2, OrganizerName = "Monika Lewandowska", Topic = "Code Review", Date = new DateTime(2026, 05, 11), StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(16, 30, 0), Status = "confirmed" }
    };

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateTime? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var query = Reservations.AsQueryable();

        if (date.HasValue)
            query = query.Where(r => r.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = Reservations.FirstOrDefault(e => e.Id == id);
        if (reservation is null) return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation newRes)
    {
        var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == newRes.RoomId);
        if (room == null) return NotFound("Sala nie istnieje.");
        if (!room.IsActive) return BadRequest("Sala jest nieaktywna.");

        bool hasConflict = Reservations.Any(r =>
            r.RoomId == newRes.RoomId &&
            r.Date.Date == newRes.Date.Date &&
            r.Status != "cancelled" &&
            newRes.StartTime < r.EndTime && r.StartTime < newRes.EndTime);

        if (hasConflict) return Conflict("Wykryto kolizję terminów.");

        newRes.Id = Reservations.Any() ? Reservations.Max(r => r.Id) + 1 : 1;
        Reservations.Add(newRes);

        return CreatedAtAction(nameof(GetById), new { id = newRes.Id }, newRes);
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] Reservation updatedRes)
    {
        var existing = Reservations.FirstOrDefault(r => r.Id == id);
        if (existing == null) return NotFound();

        existing.RoomId = updatedRes.RoomId;
        existing.OrganizerName = updatedRes.OrganizerName;
        existing.Topic = updatedRes.Topic;
        existing.Date = updatedRes.Date;
        existing.StartTime = updatedRes.StartTime;
        existing.EndTime = updatedRes.EndTime;
        existing.Status = updatedRes.Status;

        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var res = Reservations.FirstOrDefault(e => e.Id == id);
        if (res == null) return NotFound();

        Reservations.Remove(res);
        return NoContent();
    }
}