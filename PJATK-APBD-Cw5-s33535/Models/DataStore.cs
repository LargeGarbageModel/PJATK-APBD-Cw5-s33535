namespace TrainingCenter.Models;

public static class DataStore
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Aula A", BuildingCode = "A", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Sala konferencyjna B1", BuildingCode = "B", Floor = 1, Capacity = 20, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Sala warsztatowa B2", BuildingCode = "B", Floor = 2, Capacity = 15, HasProjector = true, IsActive = true },
        new Room { Id = 5, Name = "Archiwum C0", BuildingCode = "C", Floor = 0, Capacity = 5, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation
        {
            Id = 1, RoomId = 1, OrganizerName = "Jan Nowak", Topic = "Inauguracja roku akademickiego",
            Date = new DateOnly(2026, 5, 5), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed"
        },
        new Reservation
        {
            Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska", Topic = "Warsztaty z HTTP i REST",
            Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 30), Status = "confirmed"
        },
        new Reservation
        {
            Id = 3, RoomId = 2, OrganizerName = "Piotr Wiśniewski", Topic = "Wprowadzenie do Docker",
            Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "planned"
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Maria Zielińska", Topic = "Spotkanie zespołu",
            Date = new DateOnly(2026, 5, 8), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 30), Status = "confirmed"
        },
        new Reservation
        {
            Id = 5, RoomId = 4, OrganizerName = "Tomasz Lewandowski", Topic = "Szkolenie z bezpieczeństwa IT",
            Date = new DateOnly(2026, 4, 30), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(10, 0), Status = "cancelled"
        },
        new Reservation
        {
            Id = 6, RoomId = 1, OrganizerName = "Karolina Dąbrowska", Topic = "Konferencja DevOps",
            Date = new DateOnly(2026, 6, 15), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(17, 0), Status = "planned"
        }
    };

    private static int _nextRoomId = 6;
    private static int _nextReservationId = 7;

    public static int NextRoomId() => _nextRoomId++;
    public static int NextReservationId() => _nextReservationId++;
}
