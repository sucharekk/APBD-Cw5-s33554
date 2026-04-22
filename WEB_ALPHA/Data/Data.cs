using WEB_ALPHA.Models;

namespace WEB_ALPHA.Data;

public class Data
{

public static List<Room> Rooms = new List<Room>
    {
        new Room { Id = 1, Name = "Sala A1", BuildingCode = "B-01", Floor = 1, Capacity = 15, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Sala B2", BuildingCode = "B-01", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Gabinet C", BuildingCode = "A-12", Floor = 2, Capacity = 4, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Audytorium Maxim", BuildingCode = "C-05", Floor = 0, Capacity = 150, HasProjector = true, IsActive = true },
        new Room { Id = 5, Name = "Brainstorm Room", BuildingCode = "B-01", Floor = 3, Capacity = 10, HasProjector = true, IsActive = true },
        new Room { Id = 6, Name = "Warsztatowa 1", BuildingCode = "D-03", Floor = 1, Capacity = 25, HasProjector = true, IsActive = true },
        new Room { Id = 7, Name = "Cicha Praca", BuildingCode = "A-12", Floor = 2, Capacity = 2, HasProjector = false, IsActive = true },
        new Room { Id = 8, Name = "Sala Zarządu", BuildingCode = "C-05", Floor = 5, Capacity = 12, HasProjector = true, IsActive = true },
        new Room { Id = 9, Name = "Laboratorium IT", BuildingCode = "D-03", Floor = 1, Capacity = 20, HasProjector = true, IsActive = false }, // Nieaktywna
        new Room { Id = 10, Name = "Chillout Room", BuildingCode = "B-01", Floor = 4, Capacity = 50, HasProjector = false, IsActive = true }
    };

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

    public static List<Room> Rooms1
    {
        get => Rooms;
        set => Rooms = value ?? throw new ArgumentNullException(nameof(value));
    }

    public static List<Reservation> Reservations1
    {
        get => Reservations;
        set => Reservations = value ?? throw new ArgumentNullException(nameof(value));
    }
}